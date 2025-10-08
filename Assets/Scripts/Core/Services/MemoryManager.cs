using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Profiling;

namespace MythicHamlet.Core.Services
{
    /// <summary>
    /// Manages memory optimization and garbage collection
    /// </summary>
    public class MemoryManager : MonoBehaviour
    {
        [Header("Memory Settings")]
        [SerializeField] private float memoryCheckInterval = 2f;
        [SerializeField] private long memoryWarningThresholdMB = 1024;
        [SerializeField] private bool enableAutoGC = true;
        
        public static MemoryManager Instance { get; private set; }
        
        public event Action<MemoryStatus> OnMemoryStatusChanged;
        public MemoryStatus CurrentMemoryStatus { get; private set; } = MemoryStatus.Normal;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                StartCoroutine(MemoryMonitorLoop());
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private IEnumerator MemoryMonitorLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(memoryCheckInterval);
                
                long totalMemory = GC.GetTotalMemory(false) / (1024 * 1024);
                MemoryStatus newStatus = DetermineMemoryStatus(totalMemory);
                
                if (newStatus != CurrentMemoryStatus)
                {
                    CurrentMemoryStatus = newStatus;
                    OnMemoryStatusChanged?.Invoke(newStatus);
                }
            }
        }
        
        private MemoryStatus DetermineMemoryStatus(long memoryMB)
        {
            if (memoryMB >= memoryWarningThresholdMB * 1.5f)
                return MemoryStatus.Critical;
            else if (memoryMB >= memoryWarningThresholdMB)
                return MemoryStatus.Warning;
            else
                return MemoryStatus.Normal;
        }
        
        public void OptimizeMemoryUsage(bool aggressive = false)
        {
            if (aggressive)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            else
            {
                GC.Collect();
            }
            
            Resources.UnloadUnusedAssets();
        }
    }
    
    public enum MemoryStatus
    {
        Normal,
        Warning,
        Critical
    }
}