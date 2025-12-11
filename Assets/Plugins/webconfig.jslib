mergeInto(LibraryManager.library, {
  GetWebAppInfo: function () {
      let configStr = '{"UosAppId":"","UosAppSecret":"","RoomProfileUUID":""}';
      if(window.getAppInfoForSyncRelayPlayground) {
        configStr = window.getAppInfoForSyncRelayPlayground();
      }
      const bufferSize = lengthBytesUTF8(configStr) + 1;
      const buffer = _malloc(bufferSize);
      stringToUTF8(configStr, buffer, bufferSize);
      return buffer;
  },
  getAppInfoForRemoteConfigPlayground: function () {
    let returnStr = '{"AppID":"","AppSecret":""}';
    if(window.getAppInfoForRemoteConfigPlayground) {
      returnStr = window.getAppInfoForRemoteConfigPlayground();
    }
    let bufferSize = lengthBytesUTF8(returnStr) + 1;
    let buffer = _malloc(bufferSize);
    stringToUTF8(returnStr, buffer, bufferSize);
    return buffer;
  },
});
