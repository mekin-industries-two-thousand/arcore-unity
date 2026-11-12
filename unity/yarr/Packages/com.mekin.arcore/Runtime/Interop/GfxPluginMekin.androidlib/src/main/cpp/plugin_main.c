#include <android/hardware_buffer.h>
#include <android/log.h>

#define MK_LOG(...) __android_log_print(ANDROID_LOG_INFO, "mekin", __VA_ARGS__)
#define MK_WARN(...) __android_log_print(ANDROID_LOG_WARN, "mekin", __VA_ARGS__)
#define MK_ERROR(...) __android_log_print(ANDROID_LOG_ERROR, "mekin", __VA_ARGS__)

#include <stdint.h>
#include <stdbool.h>
#include <string.h>

#include <vulkan/vulkan.h>

#include "IUnityInterface.h"
#include "IUnityGraphics.h"
#include "IUnityGraphicsVulkan.h"

typedef struct {
  // Unity
  IUnityInterfaces* unity;
  IUnityGraphics* gfx;
  IUnityGraphicsVulkan* vk;

  // Hook state (written while Unity initializes Vulkan)
  PFN_vkGetInstanceProcAddr realGipa;
  PFN_vkCreateDevice realCreateDevice;
  PFN_vkEnumerateDeviceExtensionProperties enumDeviceExt;
  VkInstance hookInstance;
  bool extensionsEnabled;
} mk_globals;

static mk_globals g;

void UNITY_INTERFACE_API on_graphics_device_event(UnityGfxDeviceEventType type) {

}

VKAPI_ATTR VkResult VKAPI_CALL Hook_vkCreateDevice(VkPhysicalDevice phys,
                                                  const VkDeviceCreateInfo* ci,
                                                  const VkAllocationCallbacks* alloc,
                                                  VkDevice* outDevice) {
  MK_LOG("vkCreateDevice");
  return g.realCreateDevice(phys, ci, alloc, outDevice);
}

VKAPI_ATTR PFN_vkVoidFunction VKAPI_CALL Hook_vkGetInstanceProcAddr(VkInstance instance, const char* name) {
  MK_LOG("vkGetInstanceProcAddr(%s)", name);

  if (name && instance != VK_NULL_HANDLE && strcmp(name, "vkCreateDevice") == 0) {
    g.hookInstance = instance;
    g.realCreateDevice = (PFN_vkCreateDevice)(g.realGipa(instance, name));
    g.enumDeviceExt = (PFN_vkEnumerateDeviceExtensionProperties)(
      g.realGipa(instance, "vkEnumerateDeviceExtensionProperties"));
    if (g.realCreateDevice && g.enumDeviceExt) {
      return (PFN_vkVoidFunction)(&Hook_vkCreateDevice);
    }
  }

  return g.realGipa(instance, name);
}

PFN_vkGetInstanceProcAddr UNITY_INTERFACE_API on_vulkan_init(PFN_vkGetInstanceProcAddr gipa, void* userdata) {
  g.realGipa = gipa;
  return &Hook_vkGetInstanceProcAddr;
}

__attribute__((constructor)) static void OnLibLoaded() {
  MK_LOG(__func__);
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
