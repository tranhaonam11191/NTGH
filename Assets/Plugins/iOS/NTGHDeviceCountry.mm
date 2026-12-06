// Device country for DeviceCountry.cs: the region chosen in iOS Settings, e.g. "VN".
#import <Foundation/Foundation.h>
#include <string.h>

extern "C" {
    // IL2CPP frees the returned string with free(), so it must come from malloc (strdup).
    const char* _NTGHGetCountryCode()
    {
        NSString* code = [[NSLocale currentLocale] objectForKey:NSLocaleCountryCode];
        if (code == nil || code.length == 0)
            return NULL;
        return strdup([code UTF8String]);
    }
}
