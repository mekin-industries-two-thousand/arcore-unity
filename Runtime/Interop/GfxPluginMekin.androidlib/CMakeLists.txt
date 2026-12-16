cmake_minimum_required(VERSION 3.22)
project(GfxPluginMekin CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# glslc ships with the NDK under shader-tools/<host>/.
find_program(GLSLC glslc HINTS
  "${ANDROID_NDK}/shader-tools/linux-x86_64"
  "${ANDROID_NDK}/shader-tools/darwin-x86_64"
  "${ANDROID_NDK}/shader-tools/windows-x86_64")
if(NOT GLSLC)
  message(FATAL_ERROR "glslc not found. Pass -DGLSLC=/path/to/glslc")
endif()

set(SHADER_SRC ${CMAKE_CURRENT_SOURCE_DIR}/src/yuv_to_rgba.comp)
set(SHADER_INC ${CMAKE_CURRENT_BINARY_DIR}/yuv_to_rgba.comp.inc)
add_custom_command(
  OUTPUT ${SHADER_INC}
  COMMAND ${GLSLC} -fshader-stage=compute --target-env=vulkan1.1 -O -mfmt=c
          -o ${SHADER_INC} ${SHADER_SRC}
  DEPENDS ${SHADER_SRC}
  COMMENT "Compiling yuv_to_rgba.comp to SPIR-V")

# This is the main app library.
add_library(GfxPluginMekin SHARED
  src/main/cpp/arcore_vulkan_bridge.cpp
  ${SHADER_INC}
)

target_include_directories(GfxPluginMekin PRIVATE
  ${UNITY_PLUGIN_API_DIR}
  ${CMAKE_CURRENT_BINARY_DIR}
)

target_compile_options(GfxPluginMekin PRIVATE
  -fvisibility=hidden
  -Wall
  -Wextra
)

target_compile_definitions(GfxPluginMekin PRIVATE
  VK_USE_PLATFORM_ANDROID_KHR
  VK_NO_PROTOTYPES)

target_link_options(GfxPluginMekin PRIVATE
  -Wl,--exclude-libs,libc++_static.a
  -Wl,--exclude-libs,libc++abi.a
  -Wl,-z,max-page-size=16384
  -Wl,-z,common-page-size=16384)

target_link_libraries(GfxPluginMekin PRIVATE
  c++_static
  c++abi
  android
  log
  nativewindow
)
