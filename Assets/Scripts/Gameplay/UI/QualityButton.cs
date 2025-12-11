using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Unity.BossRoom.Gameplay.UI
{
    public class QualityButton : MonoBehaviour
    {
        [SerializeField]
        TMP_Text m_QualityBtnText;

        private Dictionary<string, string> qualityTranslation = new Dictionary<string, string>
        {
            {"Low", "低画质"},
            {"Medium", "中画质"},
            {"High", "高画质"},
            {"Ultra", "超高画质"},
        };
        
        private void Start()
        {
            var index = QualitySettings.GetQualityLevel();
            m_QualityBtnText.text =  GetTranslatedQualityName(QualitySettings.names[index]);
        }

        public void SetQualitySettings()
        {
            var qualityLevels = QualitySettings.names.Length - 1;
            var currentLevel = QualitySettings.GetQualityLevel();

            if (currentLevel < qualityLevels)
            {
                QualitySettings.IncreaseLevel();
            }
            else
            {
                QualitySettings.SetQualityLevel(0);
            }

            m_QualityBtnText.text = GetTranslatedQualityName(QualitySettings.names[QualitySettings.GetQualityLevel()]);
        }

        private string GetTranslatedQualityName(string qualityName)
        {
            return qualityTranslation.TryGetValue(qualityName, out var translatedName) ? translatedName : qualityName;
        }
    }
}


