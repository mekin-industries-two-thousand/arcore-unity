#include <android/log.h>

#include <stdint.h>

static void* s_interfaces = 0;

void UnityPluginLoad(void* interfaces) {
  s_interfaces = interfaces;
}

intptr_t mkGetInterfaces() {
  __android_log_print(ANDROID_LOG_INFO, "mekin", "Got your interface right here! %p", s_interfaces);
  return (intptr_t)s_interfaces;
}

int mkEcho(int value) {
  return value;
}
