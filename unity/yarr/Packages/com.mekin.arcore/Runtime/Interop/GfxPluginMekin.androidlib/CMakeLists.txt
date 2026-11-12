cmake_minimum_required(VERSION 3.22)

# This is the main app library.
add_library(GfxPluginMekin SHARED
  src/main/cpp/plugin_main.c
)

target_include_directories(GfxPluginMekin PRIVATE
  "${UNITY_PLUGIN_API_DIR}"
)

# target_include_directories(GfxPluginMekin PRIVATE
#            YYY)
target_link_libraries(GfxPluginMekin
  android
  log
)
