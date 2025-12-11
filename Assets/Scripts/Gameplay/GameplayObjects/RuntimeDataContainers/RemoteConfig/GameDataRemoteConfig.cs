using UnityEngine;
using Unity.UOS.Config;
using Unity.UOS.Config.Model;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using Cloud;
using Unity.BossRoom.Gameplay.GameplayObjects.Character;
using Unity.UOS.Auth;
using Unity.UOS.Common;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Unity.BossRoom.Gameplay.GameplayObjects.RemoteConfig
{
    public class GameDataRemoteConfig
    {
        private const string k_UserID = "123456";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern string getAppInfoForRemoteConfigPlayground();

        private class WebConfig
        {
            public string AppID;
            public string AppSecret;
        }
#endif

        public static async Task Init()
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
            // 读取网页配置
            var webConfig = JsonUtility.FromJson<WebConfig>(getAppInfoForRemoteConfigPlayground());
            if (!String.IsNullOrEmpty(webConfig.AppID) && !String.IsNullOrEmpty(webConfig.AppSecret))
            {
                Settings.AppID = webConfig.AppID;
                Settings.AppSecret = webConfig.AppSecret;
            }
#endif

                RemoteConfigSDK.Initialize(false);
                await AuthTokenManager.GenerateAccessToken(k_UserID);
                await GetConfig();
            }
            catch (RemoteConfigException e)
            {
                Debug.LogWarning(e.Message);
            }

        }

        private static async Task GetConfig()
        {
            var req = new GetPlayerOverridesRequest
            {
                UserId = k_UserID,
            };
            var result = await RemoteConfigSDK.GetPlayerSettingsOverridesAsync(req);

            if (result.IsSuccess())
            {
                var response = result.data;
                var settings = new Dictionary<string, Setting>();
                foreach (var kvp in response.Settings)
                {
                    if (!settings.ContainsKey(kvp.Key))
                    {
                        settings.Add(kvp.Key, kvp.Value);
                    }
                }
                SetGameDataBySettings(settings);
            }
            else
            {
                throw new Exception("获取远程配置失败");
            }
        }

        private static void SetSkill(Skill config, Actions.Action characterAction )
        {
            if (config == null) return;
            if (config.Amount != 0)
            {
                characterAction.Config.Amount = config.Amount;
            }

            if (config.Projectiles != null)
            {
                int minSize = Math.Min(config.Projectiles.Count, characterAction.Config.Projectiles.Length);

                for (int i = 0; i < minSize; i += 1)
                {
                    characterAction.Config.Projectiles[i].Damage = config.Projectiles[i].Damage;
                }
            }

            if (config.Range != 0)
            {
                characterAction.Config.Range = config.Range;
            }
        }

        private static void SetGameDataBySettings(Dictionary<string, Setting> settings)
        {
            // 读取 remote config 内容
            if (settings.TryGetValue("Character_Imp_BaseHP", out var characterImpBaseHp))
            {
                GameDataSource.Instance.CharacterDataByType[CharacterTypeEnum.Imp].BaseHP.Value =
                    Int32.Parse(characterImpBaseHp.Value);
            }

            if (settings.TryGetValue("Character_ImpBoss_BaseHP", out var characterImpBossBaseHp))
            {
                GameDataSource.Instance.CharacterDataByType[CharacterTypeEnum.ImpBoss].BaseHP.Value =
                    Int32.Parse(characterImpBossBaseHp.Value);
            }

            if (settings.TryGetValue("Character", out var characterRemoteConfig))
            {
                // 解析配置
                var jsonStr = "{\"Data\": {data}}".Replace("{data}", characterRemoteConfig.Value);
                var characterConfig = JsonUtility.FromJson<CharacterConfig>(jsonStr);

                foreach (var config in characterConfig.Data)
                {
                    if (Enum.TryParse(config.Type, out CharacterTypeEnum type))
                    {
                        var character = GameDataSource.Instance.CharacterDataByType[type];

                        if (config.BaseHP != 0)
                        {
                            character.BaseHP.Value = config.BaseHP;
                        }

                        SetSkill(config.Skill1, character.Skill1);
                        SetSkill(config.Skill2, character.Skill2);
                        SetSkill(config.Skill3, character.Skill3);
                    }
                }
            }

        }
    }
}
