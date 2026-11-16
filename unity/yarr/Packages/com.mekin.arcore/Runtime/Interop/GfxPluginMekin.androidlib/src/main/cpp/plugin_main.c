#include <android/hardware_buffer.h>
#include <android/log.h>

#include <stdbool.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

#include <vulkan/vulkan.h>
#include <vulkan/vulkan_android.h>

#include "IUnityInterface.h"
#include "IUnityGraphics.h"
#include "IUnityGraphicsVulkan.h"

#define MK_LOG(...)       __android_log_print(ANDROID_LOG_INFO,  "mekin", __VA_ARGS__)
#define MK_WARN(...)      __android_log_print(ANDROID_LOG_WARN,  "mekin", __VA_ARGS__)
#define MK_ERROR(...)     __android_log_print(ANDROID_LOG_ERROR, "mekin", __VA_ARGS__)
#define mk_countof(a)     (sizeof(a) / sizeof(*(a)))

#define MK_FUNCTION_LIST(_)                               \
  _(vkGetAndroidHardwareBufferPropertiesANDROID)          \
  _(vkDeviceWaitIdle)                                     \
  _(vkCreateSampler)                                      \
  _(vkDestroySampler)                                     \
  _(vkCreateDescriptorSetLayout)                          \
  _(vkDestroyDescriptorSetLayout)                         \
  _(vkCreatePipelineLayout)                               \
  _(vkDestroyPipelineLayout)                              \
  _(vkCreateShaderModule)                                 \
  _(vkDestroyShaderModule)                                \
  _(vkCreateComputePipelines)                             \
  _(vkDestroyPipeline)                                    \
  _(vkCreateDescriptorPool)                               \
  _(vkDestroyDescriptorPool)                              \
  _(vkAllocateDescriptorSets)                             \
  _(vkFreeDescriptorSets)                                 \
  _(vkUpdateDescriptorSets)                               \
  _(vkCreateImage)                                        \
  _(vkDestroyImage)                                       \
  _(vkAllocateMemory)                                     \
  _(vkFreeMemory)                                         \
  _(vkBindImageMemory)                                    \
  _(vkGetImageMemoryRequirements)                         \
  _(vkCreateImageView)                                    \
  _(vkDestroyImageView)                                   \
  _(vkCmdPipelineBarrier)                                 \
  _(vkCmdBindPipeline)                                    \
  _(vkCmdBindDescriptorSets)                              \
  _(vkCmdDispatch)

typedef struct {
#define X(name) PFN_##name name;
    MK_FUNCTION_LIST(X)
#undef X

    PFN_vkCreateSamplerYcbcrConversion vkCreateSamplerYcbcrConversion;
    PFN_vkDestroySamplerYcbcrConversion vkDestroySamplerYcbcrConversion;
} mk_function_table;

typedef struct {
  // Unity
  IUnityInterfaces* unity;
  IUnityGraphics* gfx;
  IUnityGraphicsVulkan* vk;

  UnityVulkanInstance unity_vulkan_instance;

  // Hook state (written while Unity initializes Vulkan)
  PFN_vkGetInstanceProcAddr real_gipa;
  PFN_vkCreateDevice real_create_device;
  PFN_vkEnumerateDeviceExtensionProperties enumerate_device_extension_properties;
  VkInstance hook_instance;
  bool supported;
  bool extensions_enabled;

  mk_function_table fn;
  PFN_vkGetPhysicalDeviceMemoryProperties vkGetPhysicalDeviceMemoryProperties;
  VkPhysicalDeviceMemoryProperties memory_properties;

} mk_globals;

static mk_globals g;

bool load_vulkan_functions(PFN_vkGetInstanceProcAddr get_instance_proc_addr) {
  MK_LOG(__func__);

  PFN_vkGetDeviceProcAddr get_device_proc_addr = (PFN_vkGetDeviceProcAddr)
    get_instance_proc_addr(g.unity_vulkan_instance.instance, "vkGetDeviceProcAddr");

  if (!get_device_proc_addr) {
    MK_ERROR("Could not get vkGetDeviceProcAddr");
    return false;
  }

  bool ok = true;

#define _(n)                                                                \
  g.fn.n = (PFN_##n)(get_device_proc_addr(g.unity_vulkan_instance.device, #n));                   \
  if (!g.fn.n) { MK_ERROR("Missing Vulkan function " #n); ok = false; }
  MK_FUNCTION_LIST(_)
#undef X

  g.fn.vkCreateSamplerYcbcrConversion =
    (PFN_vkCreateSamplerYcbcrConversion)(get_device_proc_addr(g.unity_vulkan_instance.device, "vkCreateSamplerYcbcrConversion"));
  g.fn.vkDestroySamplerYcbcrConversion =
    (PFN_vkDestroySamplerYcbcrConversion)(get_device_proc_addr(g.unity_vulkan_instance.device, "vkDestroySamplerYcbcrConversion"));
  if (!g.fn.vkCreateSamplerYcbcrConversion) {
    g.fn.vkCreateSamplerYcbcrConversion =
      (PFN_vkCreateSamplerYcbcrConversion)(get_device_proc_addr(g.unity_vulkan_instance.device, "vkCreateSamplerYcbcrConversionKHR"));
    g.fn.vkDestroySamplerYcbcrConversion =
      (PFN_vkDestroySamplerYcbcrConversion)(get_device_proc_addr(g.unity_vulkan_instance.device, "vkDestroySamplerYcbcrConversionKHR"));
  }

  if (!g.fn.vkCreateSamplerYcbcrConversion || !g.fn.vkDestroySamplerYcbcrConversion) {
    MK_ERROR("Missing vkCreateSamplerYcbcrConversion or vkDestroySamplerYcbcrConversion");
    ok = false;
  }

  g.vkGetPhysicalDeviceMemoryProperties = (PFN_vkGetPhysicalDeviceMemoryProperties)(
    get_instance_proc_addr(g.unity_vulkan_instance.instance, "vkGetPhysicalDeviceMemoryProperties"));

  if (!g.vkGetPhysicalDeviceMemoryProperties) {
    MK_ERROR("Could not get vkGetPhysicalDeviceMemoryProperties");
    ok = false;
  }

  return ok;
}

static void initialize_vulkan() {
  MK_LOG(__func__);

  if (g.supported) return; // already initialized (UnityPluginLoad calls us once manually)
  g.unity_vulkan_instance = g.vk->Instance();

  // if (!g.extensions_enabled) {
  //     LOGW("Hardware buffer extensions were not enabled on Unity's device; use the CPU image path");
  //     return;
  // }

  PFN_vkGetInstanceProcAddr get_instance_proc_addr = g.real_gipa ? g.real_gipa : g.unity_vulkan_instance.getInstanceProcAddr;
  if (!get_instance_proc_addr || !load_vulkan_functions(get_instance_proc_addr)) {
    MK_ERROR("Could not load Vulkan functions");
    return;
  }

  g.vkGetPhysicalDeviceMemoryProperties(g.unity_vulkan_instance.physicalDevice, &g.memory_properties);
  // if (!CreateSharedObjects()) {
  //   LOGE("Failed to create shared Vulkan objects");
  //   return;
  // }

  // The conversion records compute work, so it must run outside a render pass
  // and Unity must re-bind its own pipeline/descriptor state afterwards.
  // UnityVulkanPluginEventConfig cfg{};
  // cfg.renderPassPrecondition = kUnityVulkanRenderPass_EnsureOutside;
  // cfg.graphicsQueueAccess = kUnityVulkanGraphicsQueueAccess_DontCare;
  // cfg.flags = kUnityVulkanEventConfigFlag_ModifiesCommandBuffersState;
  // g.vk->ConfigureEvent(kEventConvert, &cfg);

  g.supported = true;
  MK_LOG("Vulkan hardware buffer bridge ready");
}

static void UNITY_INTERFACE_API on_graphics_device_event(UnityGfxDeviceEventType type) {
  switch (type) {
    case kUnityGfxDeviceEventInitialize: {
      if (g.gfx->GetRenderer() == kUnityGfxRendererVulkan) {
        initialize_vulkan();
      }
    } break;
    case kUnityGfxDeviceEventShutdown: {
      // todo(tim)
      // ShutdownVulkan();
    } break;
    default: break;
  }
}

static void* FindInChain(const void* ptr, VkStructureType type) {
  VkBaseInStructure* node = (VkBaseInStructure*)ptr;

  while (node) {
    if (node->sType == type) {
      return node;
    }

    node = (VkBaseInStructure*)node->pNext;
  }

  return NULL;
}

VKAPI_ATTR VkResult VKAPI_CALL Hook_vkCreateDevice(VkPhysicalDevice phys,
                                                  const VkDeviceCreateInfo* ci,
                                                  const VkAllocationCallbacks* alloc,
                                                  VkDevice* outDevice) {
  MK_LOG("Enabled extensions:");

  const char* required_extensions[] = {
    VK_ANDROID_EXTERNAL_MEMORY_ANDROID_HARDWARE_BUFFER_EXTENSION_NAME,
    VK_EXT_QUEUE_FAMILY_FOREIGN_EXTENSION_NAME
  };

  bool extension_enabled[mk_countof(required_extensions)] = {};

  for (int i = 0; i < ci->enabledExtensionCount; i++) {
    MK_LOG("-  %s", ci->ppEnabledExtensionNames[i]);
    for (size_t j = 0; j < mk_countof(required_extensions); j++) {
      if (!extension_enabled[j] && strcmp(ci->ppEnabledExtensionNames[i], required_extensions[j]) == 0) {
        MK_LOG("+ Found required extension %s", ci->ppEnabledExtensionNames[i]);
        extension_enabled[j] = true;
      }
    }
  }

  g.extensions_enabled = true;
  for (size_t i = 0; i < mk_countof(required_extensions); i++) {
    if (!extension_enabled[i]) {
      g.extensions_enabled = false;
    }
  }

  if (g.extensions_enabled) {
    MK_LOG("Required Vulkan extensions are already enabled.");
  } else {
    MK_WARN("Not all required vulkan extensions are enabled.");

    bool extension_available[mk_countof(required_extensions)] = {};
    memcpy(extension_available, extension_enabled, sizeof(extension_enabled));

    // Enumerate available extensions
    uint32_t extension_count = 0;
    g.enumerate_device_extension_properties(phys, NULL, &extension_count, NULL);
    VkExtensionProperties* available_extensions = malloc(sizeof(VkExtensionProperties) * extension_count);
    g.enumerate_device_extension_properties(phys, NULL, &extension_count, available_extensions);

    for (uint32_t i = 0; i < extension_count; i++) {
      for (size_t j = 0; j < mk_countof(required_extensions); j++) {
        if (!extension_enabled[j] && strcmp(available_extensions[i].extensionName, required_extensions[j]) == 0) {
          extension_available[j] = true;
        }
      }
    }

    // todo(tim): enable extensions

    free(available_extensions);
  }

  VkDeviceCreateInfo modified = *ci;
  VkPhysicalDeviceSamplerYcbcrConversionFeatures ycbcrFeature = {
    .sType = VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_SAMPLER_YCBCR_CONVERSION_FEATURES,
    .samplerYcbcrConversion = VK_TRUE,
  };

  {
    VkPhysicalDeviceVulkan11Features* vk11Features =
      (VkPhysicalDeviceVulkan11Features*)FindInChain(ci->pNext, VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_1_FEATURES);
    if (vk11Features) {
      MK_LOG("Set VkPhysicalDeviceVulkan11Features::samplerYcbcrConversion = VK_TRUE");
      vk11Features->samplerYcbcrConversion = VK_TRUE;
    } else {
      VkPhysicalDeviceSamplerYcbcrConversionFeatures* samplerFeatures =
        (VkPhysicalDeviceSamplerYcbcrConversionFeatures*)FindInChain(ci->pNext, VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_SAMPLER_YCBCR_CONVERSION_FEATURES);
      if (samplerFeatures) {
        MK_LOG("Set VkPhysicalDeviceSamplerYcbcrConversionFeatures::samplerYcbcrConversion = VK_TRUE");
        samplerFeatures->samplerYcbcrConversion = VK_TRUE;
      } else {
        MK_WARN("Could not find VkPhysicalDeviceVulkan11Features or VkPhysicalDeviceSamplerYcbcrConversionFeatures. Adding.");
        ycbcrFeature.pNext = ci->pNext;
        modified.pNext = &ycbcrFeature;
      }
    }
  }

  VkResult result = g.real_create_device(phys, &modified, alloc, outDevice);
  if (result != VK_SUCCESS) {
    g.extensions_enabled = false;
  }
  return result;
}

VKAPI_ATTR PFN_vkVoidFunction VKAPI_CALL Hook_vkGetInstanceProcAddr(VkInstance instance, const char* name) {
  MK_LOG("vkGetInstanceProcAddr(%s)", name);

  if (name && instance != VK_NULL_HANDLE && strcmp(name, "vkCreateDevice") == 0) {
    g.hook_instance = instance;
    g.real_create_device = (PFN_vkCreateDevice)(g.real_gipa(instance, name));
    g.enumerate_device_extension_properties = (PFN_vkEnumerateDeviceExtensionProperties)(
      g.real_gipa(instance, "vkEnumerateDeviceExtensionProperties"));
    if (g.real_create_device && g.enumerate_device_extension_properties) {
      return (PFN_vkVoidFunction)(&Hook_vkCreateDevice);
    }
  }

  return g.real_gipa(instance, name);
}

PFN_vkGetInstanceProcAddr UNITY_INTERFACE_API on_vulkan_init(PFN_vkGetInstanceProcAddr get_instance_proc_addr, void* userdata) {
  g.real_gipa = get_instance_proc_addr;
  return &Hook_vkGetInstanceProcAddr;
}

void UNITY_INTERFACE_EXPORT UNITY_INTERFACE_API UnityPluginLoad(IUnityInterfaces* interfaces) {
  MK_LOG(__func__);

  g.unity = interfaces;

  g.gfx = UNITY_GET_INTERFACE(interfaces, IUnityGraphics);
  g.vk = UNITY_GET_INTERFACE(interfaces, IUnityGraphicsVulkan);

  if (g.vk) {
    // Must happen before Unity creates its Vulkan device, which is why the
    // plugin has to be marked "Load on startup".
    if (!g.vk->InterceptInitialization(&on_vulkan_init, NULL)) {
      MK_ERROR("InterceptInitialization failed (plugin loaded too late?)");
    }
  } else {
    MK_WARN("Vulkan interface is null");
  }

  g.gfx->RegisterDeviceEventCallback(on_graphics_device_event);

  // Standard Unity pattern: the device may already exist when we load.
  on_graphics_device_event(kUnityGfxDeviceEventInitialize);
}

int mkEcho(int value) {
  MK_LOG("%s: %d", __func__, value);
  return value;
}

uint32_t mkGetFormatFeatures(AHardwareBuffer* ahb) {
  AHardwareBuffer_Desc desc = {};
  AHardwareBuffer_describe(ahb, &desc);

  VkAndroidHardwareBufferFormatPropertiesANDROID format = {
    .sType = VK_STRUCTURE_TYPE_ANDROID_HARDWARE_BUFFER_FORMAT_PROPERTIES_ANDROID,
  };

  VkAndroidHardwareBufferPropertiesANDROID props = {
    .sType = VK_STRUCTURE_TYPE_ANDROID_HARDWARE_BUFFER_PROPERTIES_ANDROID,
    .pNext = &format,
  };

  if (!g.fn.vkGetAndroidHardwareBufferPropertiesANDROID) {
    MK_ERROR("vkGetAndroidHardwareBufferPropertiesANDROID has not been loaded.");
    return 0;
  }

  if (g.fn.vkGetAndroidHardwareBufferPropertiesANDROID(g.unity_vulkan_instance.device, ahb, &props) != VK_SUCCESS) {
    MK_ERROR("vkGetAndroidHardwareBufferPropertiesANDROID failed");
    return 0;
  }

  if (!(format.formatFeatures & VK_FORMAT_FEATURE_SAMPLED_IMAGE_BIT)) {
    MK_ERROR("Hardware buffer format is not sampleable");
    return 0;
  }


  return format.formatFeatures;
}
