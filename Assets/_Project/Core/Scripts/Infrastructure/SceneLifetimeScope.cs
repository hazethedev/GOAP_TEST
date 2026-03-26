using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using VContainer;
using VContainer.Unity;

namespace hazethedev.Infrastructure
{
    public class SceneLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<OnScreenStick>();
        }
    }
}