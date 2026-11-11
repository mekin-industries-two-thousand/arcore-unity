cmake_minimum_required(VERSION 3.4.1)

# This is the main app library.
add_library(mekin SHARED
           src/main/cpp/plugin_main.c
)

# target_include_directories(mekin PRIVATE
#            YYY)
target_link_libraries(mekin
                      android
                      log)
