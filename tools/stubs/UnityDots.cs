#pragma warning disable CS8981
// A small model of the Unity DOTS packages (Collections, Jobs, Burst, Mathematics, Entities) for compile checks only.
namespace Unity.Collections
{
    public enum Allocator { Invalid, None, Temp, TempJob, Persistent }
    public enum NativeArrayOptions { UninitializedMemory, ClearMemory }
    public struct NativeArray<T> : System.IDisposable where T : struct
    {
        public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory) { }
        public int Length => 0; public bool IsCreated => false;
        public T this[int index] { get => default; set { } }
        public void Dispose() { } public Unity.Jobs.JobHandle Dispose(Unity.Jobs.JobHandle dependsOn) => default;
        public T[] ToArray() => null;
    }
    [System.AttributeUsage(System.AttributeTargets.Field | System.AttributeTargets.Parameter)] public sealed class ReadOnlyAttribute : System.Attribute { }
    [System.AttributeUsage(System.AttributeTargets.Field)] public sealed class WriteOnlyAttribute : System.Attribute { }
}
namespace Unity.Jobs
{
    public struct JobHandle { public void Complete() { } public bool IsCompleted => true; public static void ScheduleBatchedJobs() { } }
    public interface IJob { void Execute(); }
    public interface IJobParallelFor { void Execute(int index); }
    public static class IJobExtensions { public static JobHandle Schedule<T>(this T job, JobHandle dependsOn = default) where T : struct, IJob => default; public static void Run<T>(this T job) where T : struct, IJob { } }
    public static class IJobParallelForExtensions { public static JobHandle Schedule<T>(this T job, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = default) where T : struct, IJobParallelFor => default; }
}
namespace UnityEngine.Jobs
{
    public struct TransformAccess { public UnityEngine.Vector3 position { get; set; } public UnityEngine.Quaternion rotation { get; set; } public UnityEngine.Vector3 localPosition { get; set; } }
    public struct TransformAccessArray : System.IDisposable { public TransformAccessArray(UnityEngine.Transform[] transforms, int desiredJobCount = -1) { } public TransformAccessArray(int capacity, int desiredJobCount = -1) { } public void Add(UnityEngine.Transform t) { } public int length => 0; public bool isCreated => false; public void Dispose() { } }
    public interface IJobParallelForTransform { void Execute(int index, TransformAccess transform); }
    public static class IJobParallelForTransformExtensions { public static Unity.Jobs.JobHandle Schedule<T>(this T job, TransformAccessArray transforms, Unity.Jobs.JobHandle dependsOn = default) where T : struct, IJobParallelForTransform => default; }
}
namespace Unity.Burst
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct | System.AttributeTargets.Method)] public sealed class BurstCompileAttribute : System.Attribute { }
}
namespace Unity.Mathematics
{
    public struct float3
    {
        public float x, y, z;
        public float3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static float3 operator +(float3 a, float3 b) => default; public static float3 operator -(float3 a, float3 b) => default;
        public static float3 operator *(float3 a, float b) => default; public static float3 operator *(float a, float3 b) => default;
        public static implicit operator UnityEngine.Vector3(float3 v) => default; public static implicit operator float3(UnityEngine.Vector3 v) => default;
    }
    public static class math
    {
        public static float sin(float x) => 0; public static float cos(float x) => 0; public static float length(float3 v) => 0;
        public static float3 normalize(float3 v) => default; public static float3 up() => default; public const float PI = 3.14159265f;
    }
    public struct quaternion { public static quaternion RotateY(float angle) => default; public static quaternion identity => default; public static quaternion operator *(quaternion a, quaternion b) => default; }
}
namespace Unity.Transforms
{
    public struct LocalTransform : Unity.Entities.IComponentData
    {
        public Unity.Mathematics.float3 Position; public Unity.Mathematics.quaternion Rotation; public float Scale;
        public static LocalTransform FromPosition(Unity.Mathematics.float3 p) => default;
    }
}
namespace Unity.Entities
{
    public interface IComponentData { }
    public struct Entity { }
    public struct SystemState { public EntityManager EntityManager => default; public void RequireForUpdate<T>() { } public Unity.Jobs.JobHandle Dependency { get; set; } }
    public struct EntityManager { public Entity CreateEntity() => default; public void AddComponentData<T>(Entity e, T c) where T : struct, IComponentData { } public Entity Instantiate(Entity prefab) => default; public void SetComponentData<T>(Entity e, T c) where T : struct, IComponentData { } }
    public interface ISystem { void OnCreate(ref SystemState state) { } void OnUpdate(ref SystemState state) { } void OnDestroy(ref SystemState state) { } }
    public interface IJobEntity { }
    public static class IJobEntityExtensions { public static Unity.Jobs.JobHandle ScheduleParallel<T>(this T job, Unity.Jobs.JobHandle dependsOn = default) where T : struct, IJobEntity => default; public static void ScheduleParallel<T>(this T job) where T : struct, IJobEntity { } }
    public struct RefRW<T> where T : struct { public ref T ValueRW => throw null; public ref readonly T ValueRO => throw null; }
    public struct RefRO<T> where T : struct { public ref readonly T ValueRO => throw null; }
    public struct TimeData { public float DeltaTime => 0; public double ElapsedTime => 0; }
    public static class SystemAPI
    {
        public static TimeData Time => default;
        public static System.Collections.Generic.IEnumerable<(T1, T2)> Query<T1, T2>() => null;
        public static T GetSingleton<T>() where T : struct, IComponentData => default;
    }
    public abstract class Baker<T> where T : UnityEngine.Component
    {
        public abstract void Bake(T authoring);
        public Entity GetEntity(TransformUsageFlags flags) => default;
        public void AddComponent<TC>(Entity e, TC c) where TC : struct, IComponentData { }
    }
    [System.Flags] public enum TransformUsageFlags { None = 0, Renderable = 1, Dynamic = 2, WorldSpace = 4 }
}
