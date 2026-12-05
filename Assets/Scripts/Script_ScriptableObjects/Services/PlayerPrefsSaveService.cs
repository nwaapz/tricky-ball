using DataStructure.SaveData;
using Export;
using UnityEngine;

namespace ScriptableObjects.Services
{
    [CreateAssetMenu(menuName = "Services/Player Save Service", fileName = "PlayerPrefsSaveService")]
    public class PlayerPrefsSaveService : ScriptableObject
    {
        public static PlayerPrefsSaveService Main
        {
            get
            {
                if (!_main)
                {
                    _main = Resources.Load<PlayerPrefsSaveService>("PlayerPrefsSaveService");
                }
                return _main;
            }
        }
        private static PlayerPrefsSaveService _main;

        private PlayerSaveData _data;
        private bool _isLoaded;

        public PlayerSaveData Data
        {
            get
            {
                EnsureLoaded();
                return _data;
            }
        }

        public void Load()
        {
            _data = PlayerDataJsonExporter.LoadJson();

            if (_data == null)
            {
                _data = new PlayerSaveData();
                Save();
            }

            _isLoaded = true;
        }

        public void Save()
        {
            EnsureLoadedWithoutRecursion();
            PlayerDataJsonExporter.SaveJson(_data);
        }

        private void EnsureLoaded()
        {
            if (!_isLoaded)
                Load();
        }

        private void EnsureLoadedWithoutRecursion()
        {
            if (_data == null)
                _data = new PlayerSaveData();
        }

    }
}
