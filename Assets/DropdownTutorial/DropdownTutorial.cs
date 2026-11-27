/*
 * Copyright (c) 2026 Irene Reisner-Kollmann
 * https://reko3d.com
 * SPDX-License-Identifier: MIT
 */

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Reko
{

    public class DropdownTutorial : MonoBehaviour
    {
        /// <summary>
        /// Used for the Enum Dropdown in UXML
        /// </summary>
        public enum Difficulty
        {
            Easy,
            Normal,
            Hard
        }

        
        private DropdownField m_language;
        private EnumField m_difficulty;

        private void Awake()
        {
            var uiDocument = GetComponent<UIDocument>();
            var rootVisualElement = uiDocument.rootVisualElement;
            
            m_language = rootVisualElement.Q<DropdownField>("settings__language");
            m_language.RegisterValueChangedCallback(OnLanguageChanged);
            
            m_difficulty = rootVisualElement.Q<EnumField>("settings__difficulty");
            m_difficulty.RegisterValueChangedCallback(OnDifficultyChanged);
        }

        private void OnDifficultyChanged(ChangeEvent<Enum> evt)
        {
            Debug.Log("Difficulty changed to " + evt.newValue);
        }

        private void OnLanguageChanged(ChangeEvent<string> evt)
        {
            Debug.Log("Language changed to " + evt.newValue);
        }


        private void OnDestroy()
        {
            m_language.UnregisterValueChangedCallback(OnLanguageChanged);
            m_difficulty.UnregisterValueChangedCallback(OnDifficultyChanged);
        }
    }
}
