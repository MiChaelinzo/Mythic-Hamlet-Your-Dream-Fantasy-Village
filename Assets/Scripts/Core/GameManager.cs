using UnityEngine;
using MythicHamlet.Core.Services;
using MythicHamlet.Core.Interfaces;

namespace MythicHamlet.Core
{
    /// <summary>
    /// Main game manager that coordinates all systems
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Core Systems")]
        [SerializeField] private bool initializeOnStart = true;
        
        private ServiceContainer serviceContainer;
        private AssetManager assetManager;
        private MemoryManager memoryManager;
        
        public static GameManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                
                if (initializeOnStart)
                {
                    InitializeSystems();
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void InitializeSystems()
        {
            // Initialize service container
            serviceContainer = ServiceContainer.Instance;
            
            // Initialize core systems
            InitializeAssetManager();
            InitializeMemoryManager();
            
            Debug.Log("Mythic Hamlet systems initialized successfully");
        }
        
        private void InitializeAssetManager()
        {
            var assetManagerGO = new GameObject("AssetManager");
            assetManagerGO.transform.SetParent(transform);
            assetManager = assetManagerGO.AddComponent<AssetManager>();
            
            serviceContainer.RegisterService<IAssetManager>(assetManager);
        }
        
        private void InitializeMemoryManager()
        {
            var memoryManagerGO = new GameObject("MemoryManager");
            memoryManagerGO.transform.SetParent(transform);
            memoryManager = memoryManagerGO.AddComponent<MemoryManager>();
        }
    }
}