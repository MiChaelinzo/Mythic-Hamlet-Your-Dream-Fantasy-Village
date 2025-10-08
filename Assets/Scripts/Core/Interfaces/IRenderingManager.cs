using UnityEngine;
using MythicHamlet.Rendering;

namespace MythicHamlet.Core.Interfaces
{
    /// <summary>
    /// Interface for rendering management system
    /// </summary>
    public interface IRenderingManager
    {
        void OptimizeLOD(Camera viewCamera, float performanceTarget);
        void UpdateLighting(LightingConfiguration config);
        void EnableOcclusion(bool enabled);
        RenderingMetrics GetPerformanceMetrics();
        void AutoAdjustQuality(float targetFrameRate);
    }
}