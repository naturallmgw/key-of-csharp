// Hand-written stand-ins for the parts of Unity's API that the lessons use.
// tools/check.py compiles each lesson's scripts against this file, so a typo, a missing
// semicolon or a wrong type in a lesson fails the check. The signatures follow Unity 6's
// documented API; bodies are empty because nothing here ever runs.
// This is not Unity: a script that compiles here can still misbehave in the real engine.
#pragma warning disable CS0067, CS0649, CS0414, CS8618, CS0108, CS0114, CS1998
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }
        public static T Instantiate<T>(T original) where T : Object => throw null;
        public static T Instantiate<T>(T original, Transform parent) where T : Object => throw null;
        public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object => throw null;
        public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object => throw null;
        public static void Destroy(Object obj) { }
        public static void Destroy(Object obj, float t) { }
        public static void DestroyImmediate(Object obj) { }
        public static void DontDestroyOnLoad(Object target) { }
        public static T FindFirstObjectByType<T>() where T : Object => throw null;
        public static T FindAnyObjectByType<T>() where T : Object => throw null;
        public static T[] FindObjectsByType<T>(FindObjectsSortMode mode) where T : Object => throw null;
        public static implicit operator bool(Object exists) => true;
        public int GetInstanceID() => 0;
    }
    public enum FindObjectsSortMode { None, InstanceID }

    public class Component : Object
    {
        public Transform transform => throw null;
        public GameObject gameObject => throw null;
        public string tag { get; set; }
        public T GetComponent<T>() => throw null;
        public bool TryGetComponent<T>(out T component) => throw null;
        public T GetComponentInChildren<T>() => throw null;
        public T GetComponentInChildren<T>(bool includeInactive) => throw null;
        public T GetComponentInParent<T>() => throw null;
        public T[] GetComponentsInChildren<T>() => throw null;
        public T[] GetComponentsInChildren<T>(bool includeInactive) => throw null;
        public T[] GetComponents<T>() => throw null;
        public void GetComponents<T>(System.Collections.Generic.List<T> results) { }
        public T[] GetComponentsInParent<T>() => throw null;
        public Component GetComponent(System.Type type) => throw null;
        public bool CompareTag(string tag) => true;
    }
    public class Behaviour : Component { public bool enabled { get; set; } public bool isActiveAndEnabled => true; }
    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator routine) => throw null;
        public void StopCoroutine(Coroutine routine) { }
        public void StopAllCoroutines() { }
        public void Invoke(string methodName, float time) { }
        public void CancelInvoke() { } public void CancelInvoke(string methodName) { } public bool IsInvoking(string methodName) => false;
        public static void print(object message) { }
        public System.Threading.CancellationToken destroyCancellationToken => default;
    }
    public sealed class Coroutine { }
    public class YieldInstruction { }
    public sealed class WaitForSeconds : YieldInstruction { public WaitForSeconds(float seconds) { } }
    public sealed class WaitForSecondsRealtime : CustomYieldInstruction { public WaitForSecondsRealtime(float time) { } public override bool keepWaiting => false; }
    public sealed class WaitForFixedUpdate : YieldInstruction { }
    public sealed class WaitForEndOfFrame : YieldInstruction { }
    public abstract class CustomYieldInstruction : IEnumerator { public abstract bool keepWaiting { get; } public object Current => null; public bool MoveNext() => keepWaiting; public void Reset() { } }
    public sealed class WaitWhile : CustomYieldInstruction { public WaitWhile(Func<bool> predicate) { } public override bool keepWaiting => false; }
    [System.Runtime.CompilerServices.AsyncMethodBuilder(typeof(Awaitable.Builder))]
    public class Awaitable
    {
        public struct Builder
        {
            public static Builder Create() => default;
            public Awaitable Task => null;
            public void SetException(Exception e) { } public void SetResult() { }
            public void AwaitOnCompleted<TA, TS>(ref TA a, ref TS sm) where TA : System.Runtime.CompilerServices.INotifyCompletion where TS : System.Runtime.CompilerServices.IAsyncStateMachine { }
            public void AwaitUnsafeOnCompleted<TA, TS>(ref TA a, ref TS sm) where TA : System.Runtime.CompilerServices.ICriticalNotifyCompletion where TS : System.Runtime.CompilerServices.IAsyncStateMachine { }
            public void Start<TS>(ref TS sm) where TS : System.Runtime.CompilerServices.IAsyncStateMachine { }
            public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine sm) { }
        }
        public struct Awaiter : System.Runtime.CompilerServices.INotifyCompletion { public bool IsCompleted => true; public void GetResult() { } public void OnCompleted(Action continuation) { } }
        public Awaiter GetAwaiter() => default;
        public void Cancel() { } public bool IsCompleted => true;
        public static Awaitable WaitForSecondsAsync(float seconds, System.Threading.CancellationToken cancellationToken = default) => null;
        public static Awaitable NextFrameAsync(System.Threading.CancellationToken cancellationToken = default) => null;
        public static Awaitable EndOfFrameAsync(System.Threading.CancellationToken cancellationToken = default) => null;
        public static Awaitable FixedUpdateAsync(System.Threading.CancellationToken cancellationToken = default) => null;
        public static Awaitable BackgroundThreadAsync() => null;
        public static Awaitable MainThreadAsync() => null;
        public static Awaitable FromAsyncOperation(AsyncOperation op, System.Threading.CancellationToken cancellationToken = default) => null;
    }
    public struct AwaitableBuilder<T>
    {
        public static AwaitableBuilder<T> Create() => default;
        public Awaitable<T> Task => null;
        public void SetException(Exception e) { } public void SetResult(T result) { }
        public void AwaitOnCompleted<TA, TS>(ref TA a, ref TS sm) where TA : System.Runtime.CompilerServices.INotifyCompletion where TS : System.Runtime.CompilerServices.IAsyncStateMachine { }
        public void AwaitUnsafeOnCompleted<TA, TS>(ref TA a, ref TS sm) where TA : System.Runtime.CompilerServices.ICriticalNotifyCompletion where TS : System.Runtime.CompilerServices.IAsyncStateMachine { }
        public void Start<TS>(ref TS sm) where TS : System.Runtime.CompilerServices.IAsyncStateMachine { }
        public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine sm) { }
    }
    [System.Runtime.CompilerServices.AsyncMethodBuilder(typeof(AwaitableBuilder<>))]
    public class Awaitable<T>
    {
        public struct Awaiter : System.Runtime.CompilerServices.INotifyCompletion { public bool IsCompleted => true; public T GetResult() => default; public void OnCompleted(Action continuation) { } }
        public Awaiter GetAwaiter() => default;
    }
    public sealed class WaitUntil : CustomYieldInstruction { public WaitUntil(Func<bool> predicate) { } public override bool keepWaiting => false; }
    public class AsyncOperation : YieldInstruction { public bool isDone => true; public float progress => 1; public bool allowSceneActivation { get; set; } public event Action<AsyncOperation> completed; }

    public enum PrimitiveType { Sphere, Capsule, Cylinder, Cube, Plane, Quad }
    public sealed class GameObject : Object
    {
        public GameObject() { }
        public GameObject(string name) { }
        public Transform transform => throw null;
        public int layer { get; set; }
        public string tag { get; set; }
        public bool activeSelf => true;
        public bool activeInHierarchy => true;
        public void SetActive(bool value) { }
        public T GetComponent<T>() => throw null;
        public bool TryGetComponent<T>(out T component) => throw null;
        public T GetComponentInChildren<T>() => throw null;
        public T GetComponentInParent<T>() => throw null;
        public T AddComponent<T>() where T : Component => throw null;
        public Component AddComponent(System.Type componentType) => throw null;
        public T[] GetComponents<T>() => throw null;
        public T[] GetComponentsInChildren<T>(bool includeInactive = false) => throw null;
        public bool isStatic { get; set; }
        public static GameObject[] FindGameObjectsWithTag(string tag) => throw null;
        public static GameObject CreatePrimitive(PrimitiveType type) => throw null;
        public bool CompareTag(string tag) => true;
        public static GameObject FindWithTag(string tag) => throw null;
        public static GameObject Find(string name) => throw null;
    }

    public class Transform : Component, IEnumerable
    {
        public Vector3 position { get; set; }
        public Vector3 localPosition { get; set; }
        public Quaternion rotation { get; set; }
        public Quaternion localRotation { get; set; }
        public Vector3 eulerAngles { get; set; }
        public Vector3 localEulerAngles { get; set; }
        public Vector3 localScale { get; set; }
        public Vector3 lossyScale => default;
        public Vector3 forward { get; set; }
        public Vector3 right { get; set; }
        public Vector3 up { get; set; }
        public Transform parent { get; set; }
        public Transform root => throw null;
        public int childCount => 0;
        public Transform GetChild(int index) => throw null;
        public Transform Find(string n) => throw null;
        public void SetParent(Transform p) { }
        public void SetParent(Transform p, bool worldPositionStays) { }
        public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }
        public void SetLocalPositionAndRotation(Vector3 localPosition, Quaternion localRotation) { }
        public void Rotate(Vector3 eulers) { }
        public void Rotate(float xAngle, float yAngle, float zAngle) { }
        public void Rotate(float xAngle, float yAngle, float zAngle, Space relativeTo) { }
        public void Rotate(Vector3 axis, float angle) { }
        public void Rotate(Vector3 eulers, Space relativeTo) { }
        public void Translate(Vector3 translation) { }
        public void Translate(Vector3 translation, Space relativeTo) { }
        public void LookAt(Transform target) { }
        public void LookAt(Vector3 worldPosition) { }
        public Vector3 TransformDirection(Vector3 direction) => default;
        public Vector3 TransformPoint(Vector3 position) => default;
        public Vector3 InverseTransformPoint(Vector3 position) => default;
        public Vector3 InverseTransformDirection(Vector3 direction) => default;
        public Vector3 InverseTransformVector(Vector3 vector) => default;
        public Vector3 TransformVector(Vector3 vector) => default;
        public bool IsChildOf(Transform p) => false;
        public IEnumerator GetEnumerator() => throw null;
    }
    public enum Space { World, Self }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static Vector2 zero => default; public static Vector2 one => default; public static Vector2 up => default; public static Vector2 right => default; public static Vector2 down => default; public static Vector2 left => default; public static float Dot(Vector2 a, Vector2 b) => 0; public static float Distance(Vector2 a, Vector2 b) => 0; public Vector2 Scale(Vector2 a, Vector2 b) => default;
        public float magnitude => 0; public float sqrMagnitude => 0; public Vector2 normalized => default;
        public static Vector2 operator +(Vector2 a, Vector2 b) => default; public static Vector2 operator -(Vector2 a, Vector2 b) => default;
        public static Vector2 operator *(Vector2 a, float d) => default; public static Vector2 operator *(float d, Vector2 a) => default; public static Vector2 operator /(Vector2 a, float d) => default;
        public static Vector2 operator -(Vector2 a) => default;
        public static bool operator ==(Vector2 a, Vector2 b) => true; public static bool operator !=(Vector2 a, Vector2 b) => false;
        public override bool Equals(object o) => true; public override int GetHashCode() => 0;
        public static implicit operator Vector3(Vector2 v) => default; public static implicit operator Vector2(Vector3 v) => default;
        public static Vector2 ClampMagnitude(Vector2 v, float max) => default;
        public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => default;
        public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistanceDelta) => default;
        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime) => default;
    }
    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public Vector3(float x, float y) { this.x = x; this.y = y; z = 0; }
        public static Vector3 zero => default; public static Vector3 one => default;
        public static Vector3 up => default; public static Vector3 down => default; public static Vector3 forward => default;
        public static Vector3 back => default; public static Vector3 right => default; public static Vector3 left => default;
        public float magnitude => 0; public float sqrMagnitude => 0; public Vector3 normalized => default;
        public float this[int i] { get => 0; set { } }
        public static Vector3 operator +(Vector3 a, Vector3 b) => default; public static Vector3 operator -(Vector3 a, Vector3 b) => default;
        public static Vector3 operator *(Vector3 a, float d) => default; public static Vector3 operator *(float d, Vector3 a) => default;
        public static Vector3 operator /(Vector3 a, float d) => default; public static Vector3 operator -(Vector3 a) => default;
        public static bool operator ==(Vector3 a, Vector3 b) => true; public static bool operator !=(Vector3 a, Vector3 b) => false;
        public override bool Equals(object o) => true; public override int GetHashCode() => 0;
        public static float Distance(Vector3 a, Vector3 b) => 0;
        public static float Dot(Vector3 a, Vector3 b) => 0;
        public static Vector3 Cross(Vector3 a, Vector3 b) => default;
        public static float Angle(Vector3 from, Vector3 to) => 0;
        public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis) => 0;
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => default; public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) => default;
        public static Vector3 Slerp(Vector3 a, Vector3 b, float t) => default;
        public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta) => default;
        public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime) => default;
        public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal) => default;
        public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) => default;
        public static Vector3 Scale(Vector3 a, Vector3 b) => default;
        public static Vector3 Reflect(Vector3 inDirection, Vector3 inNormal) => default;
        public void Normalize() { }
    }
    public struct Quaternion
    {
        public float x, y, z, w;
        public static Quaternion identity => default;
        public Vector3 eulerAngles { get; set; }
        public static Quaternion Euler(float x, float y, float z) => default;
        public static Quaternion Euler(Vector3 euler) => default;
        public static Quaternion LookRotation(Vector3 forward) => default;
        public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) => default;
        public static Quaternion AngleAxis(float angle, Vector3 axis) => default;
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) => default;
        public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection) => default;
        public static float Dot(Quaternion a, Quaternion b) => 0;
        public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t) => default;
        public Quaternion normalized => default; public void ToAngleAxis(out float angle, out Vector3 axis) { angle = 0; axis = default; }
        public static Quaternion Lerp(Quaternion a, Quaternion b, float t) => default;
        public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta) => default;
        public static Quaternion Inverse(Quaternion rotation) => default;
        public static float Angle(Quaternion a, Quaternion b) => 0;
        public static Quaternion operator *(Quaternion a, Quaternion b) => default;
        public static Vector3 operator *(Quaternion rotation, Vector3 point) => default;
    }
    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b) { this.r = r; this.g = g; this.b = b; a = 1; }
        public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color red => default; public static Color green => default; public static Color blue => default; public static Color yellow => default;
        public static Color white => default; public static Color black => default; public static Color cyan => default; public static Color clear => default; public static Color gray => default;
        public static Color magenta => default; public static Color grey => default;
        public static Color operator *(Color c, float f) => default; public static Color operator *(float f, Color c) => default;
        public static Color operator *(Color a, Color b) => default; public static Color operator +(Color a, Color b) => default; public static Color operator -(Color a, Color b) => default;
        public static Color HSVToRGB(float h, float s, float v) => default;
        public static void RGBToHSV(Color c, out float h, out float s, out float v) { h = s = v = 0; }
        public float maxColorComponent => 0;
        public static Color Lerp(Color a, Color b, float t) => default;
    }
    public struct Rect { public float x, y, width, height; public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; } public Vector2 position => default; public Vector2 size => default; public Vector2 min => default; public Vector2 max => default; public Vector2 center => default; public float xMin => x; public float yMin => y; public float xMax => x + width; public float yMax => y + height; public bool Contains(Vector2 p) => false; public static bool operator ==(Rect a, Rect b) => true; public static bool operator !=(Rect a, Rect b) => false; public override bool Equals(object o) => true; public override int GetHashCode() => 0; }
    public struct LayerMask
    {
        public int value { get; set; }
        public static implicit operator int(LayerMask mask) => 0;
        public static implicit operator LayerMask(int intVal) => default;
        public static int GetMask(params string[] layerNames) => 0;
        public static int NameToLayer(string layerName) => 0;
    }
    public struct Ray { public Ray(Vector3 origin, Vector3 direction) { this.origin = origin; this.direction = direction; } public Vector3 origin; public Vector3 direction; public Vector3 GetPoint(float distance) => default; }
    public struct RaycastHit
    {
        public Vector3 point => default; public Vector3 normal => default; public float distance => 0;
        public Collider collider => throw null; public Transform transform => throw null; public Rigidbody rigidbody => throw null;
    }
    public struct Bounds { public Vector3 center; public Vector3 size; public Vector3 extents; public Vector3 min => default; public Vector3 max => default; public Bounds(Vector3 center, Vector3 size) { this.center = center; this.size = size; extents = default; } public bool Contains(Vector3 p) => false; public void Encapsulate(Vector3 p) { } public Vector3 ClosestPoint(Vector3 p) => default; }

    public static class Mathf
    {
        public const float PI = 3.14159265f; public const float Infinity = float.PositiveInfinity; public const float Deg2Rad = PI / 180f; public const float Rad2Deg = 180f / PI;
        public static float Sin(float f) => 0; public static float Cos(float f) => 0; public static float Tan(float f) => 0; public static float Atan2(float y, float x) => 0;
        public static float Asin(float f) => 0; public static float Acos(float f) => 0; public static float Atan(float f) => 0; public static float Log(float f) => 0;
        public static float Sqrt(float f) => 0; public static float Abs(float f) => 0; public static int Abs(int v) => 0;
        public static float Min(float a, float b) => 0; public static int Min(int a, int b) => 0; public static float Max(float a, float b) => 0; public static int Max(int a, int b) => 0; public static float Min(params float[] values) => 0; public static float Max(params float[] values) => 0; public static int Min(params int[] values) => 0; public static int Max(params int[] values) => 0;
        public static float Clamp(float value, float min, float max) => 0; public static int Clamp(int value, int min, int max) => 0; public static float Clamp01(float value) => 0;
        public static float Lerp(float a, float b, float t) => 0; public static float LerpAngle(float a, float b, float t) => 0; public static float InverseLerp(float a, float b, float value) => 0;
        public static float MoveTowards(float current, float target, float maxDelta) => 0;
        public static float SmoothStep(float from, float to, float t) => 0;
        public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime) => 0;
        public static float SmoothDampAngle(float current, float target, ref float currentVelocity, float smoothTime) => 0;
        public static float Repeat(float t, float length) => 0; public static float PingPong(float t, float length) => 0;
        public static float Sign(float f) => 0; public static float Pow(float f, float p) => 0; public static float Exp(float p) => 0; public static float Log10(float f) => 0;
        public static int RoundToInt(float f) => 0; public static float Floor(float f) => 0; public static float Ceil(float f) => 0; public static float Round(float f) => 0; public static int FloorToInt(float f) => 0; public static int CeilToInt(float f) => 0;
        public static bool Approximately(float a, float b) => true;
        public static float DeltaAngle(float current, float target) => 0;
        public static float PerlinNoise(float x, float y) => 0;
    }
    public static class Random
    {
        public static float Range(float minInclusive, float maxInclusive) => 0;
        public static int Range(int minInclusive, int maxExclusive) => 0;
        public static float value => 0;
        public static Quaternion rotation => default; public static Quaternion rotationUniform => default; public static void InitState(int seed) { } public static Color ColorHSV() => default; public static Color ColorHSV(float hMin, float hMax, float sMin, float sMax, float vMin, float vMax) => default;
        public static Vector3 insideUnitSphere => default;
        public static Vector2 insideUnitCircle => default;
        public static Vector3 onUnitSphere => default;
    }
    public static class Time
    {
        public static float realtimeSinceStartup => 0;
        public static float deltaTime => 0; public static float fixedDeltaTime { get; set; } public static float unscaledDeltaTime => 0;
        public static float time => 0; public static float unscaledTime => 0; public static float timeScale { get; set; } public static int frameCount => 0;
    }
    public static class Debug
    {
        public static void Log(object message) { } public static void Log(object message, Object context) { }
        public static void LogWarning(object message) { } public static void LogWarning(object message, Object context) { }
        public static void LogError(object message) { } public static void LogError(object message, Object context) { }
        public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration) { } public static void DrawRay(Vector3 start, Vector3 dir, Color color) { }
        public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration) { } public static void DrawLine(Vector3 start, Vector3 end, Color color) { }
        public static void Assert(bool condition) { } public static void Assert(bool condition, object message) { } public static void Assert(bool condition, object message, Object context) { }
        public static void LogFormat(string format, params object[] args) { } public static void LogException(System.Exception e) { } public static void LogException(System.Exception e, Object context) { }
        public static void DrawRay(Vector3 start, Vector3 dir) { } public static void DrawLine(Vector3 start, Vector3 end) { }
        public static void Break() { } public static bool isDebugBuild => true; public static void ClearDeveloperConsole() { }
    }
    public static class Gizmos
    {
        public static Color color { get; set; }
        public static void DrawWireSphere(Vector3 center, float radius) { } public static void DrawSphere(Vector3 center, float radius) { }
        public static void DrawLine(Vector3 from, Vector3 to) { } public static void DrawRay(Vector3 from, Vector3 direction) { }
        public static void DrawWireCube(Vector3 center, Vector3 size) { } public static void DrawCube(Vector3 center, Vector3 size) { } public static Matrix4x4 matrix { get; set; } public static void DrawWireMesh(Mesh mesh, Vector3 position, Quaternion rotation, Vector3 scale) { } public static void DrawFrustum(Vector3 center, float fov, float maxRange, float minRange, float aspect) { }
    }
    public static class Application
    {
        public static void Quit() { } public static bool isEditor => false; public static bool isPlaying => true;
        public static string persistentDataPath => ""; public static string dataPath => ""; public static void OpenURL(string url) { } public static string productName => ""; public static string companyName => ""; public static string consoleLogPath => ""; public static int targetFrameRate { get; set; }
        public static RuntimePlatform platform => default; public static string version => "";
        public static bool isMobilePlatform => false; public static bool isFocused => true; public static event System.Action lowMemory; public static event System.Action<bool> focusChanged;
    }
    public static class ScreenCapture { public static void CaptureScreenshot(string filename) { } public static void CaptureScreenshot(string filename, int superSize) { } public static Texture2D CaptureScreenshotAsTexture() => null; }
    public class TextAsset : Object { public string text => ""; public byte[] bytes => null; }
    public static class SleepTimeout { public const int NeverSleep = -1; public const int SystemSetting = -2; }
    public enum ScreenOrientation { Portrait = 1, PortraitUpsideDown, LandscapeLeft, LandscapeRight, AutoRotation }
    public enum RuntimePlatform { WindowsPlayer, OSXPlayer, LinuxPlayer, Android, IPhonePlayer, WebGLPlayer, WindowsEditor }
    public static class Cursor { public static CursorLockMode lockState { get; set; } public static bool visible { get; set; } }
    public enum CursorLockMode { None, Locked, Confined }
    public static class PlayerPrefs
    {
        public static void SetFloat(string key, float value) { } public static float GetFloat(string key, float defaultValue) => 0;
        public static void SetInt(string key, int value) { } public static int GetInt(string key, int defaultValue) => 0;
        public static void SetString(string key, string value) { } public static string GetString(string key, string defaultValue) => "";
        public static bool HasKey(string key) => false; public static void DeleteKey(string key) { } public static void Save() { }
    }
    public static class Screen { public static Rect safeArea => default; public static float dpi => 0; public static int sleepTimeout { get; set; } public static ScreenOrientation orientation { get; set; } public static bool autorotateToPortrait { get; set; } public static bool autorotateToPortraitUpsideDown { get; set; } public static bool autorotateToLandscapeLeft { get; set; } public static bool autorotateToLandscapeRight { get; set; } public static int width => 0; public static int height => 0; public static bool fullScreen { get; set; } public static Resolution[] resolutions => null; public static void SetResolution(int w, int h, FullScreenMode mode) { } public static Resolution currentResolution => default; public static FullScreenMode fullScreenMode { get; set; } public static void SetResolution(int w, int h, bool full) { } }
    public struct Resolution { public int width; public int height; public RefreshRate refreshRateRatio; }
    public struct RefreshRate { public double value => 0; }
    public enum FullScreenMode { ExclusiveFullScreen, FullScreenWindow, MaximizedWindow, Windowed }
    public static class QualitySettings { public static int vSyncCount { get; set; } public static int GetQualityLevel() => 0; public static void SetQualityLevel(int index) { } public static string[] names => null; }

    public class Collider : Component { public bool isTrigger { get; set; } public bool enabled { get; set; } public Bounds bounds => default; public Rigidbody attachedRigidbody => throw null;
        public Vector3 ClosestPoint(Vector3 position) => default; public PhysicsMaterial sharedMaterial { get; set; } public PhysicsMaterial material { get; set; } public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { hitInfo = default; return false; } }
    public class PhysicsMaterial : Object { public float dynamicFriction { get; set; } public float staticFriction { get; set; } public float bounciness { get; set; } }
    public class MeshCollider : Collider { public bool convex { get; set; } public Mesh sharedMesh { get; set; } }
    public class CapsuleCollider : Collider { public float height { get; set; } public float radius { get; set; } public Vector3 center { get; set; } }
    public class BoxCollider : Collider { public Vector3 size { get; set; } public Vector3 center { get; set; } }
    public class SphereCollider : Collider { public float radius { get; set; } }
    public class Collision { public Collider collider => throw null; public GameObject gameObject => throw null; public Transform transform => throw null; public Rigidbody rigidbody => throw null; public Vector3 relativeVelocity => default; public Vector3 impulse => default; public int contactCount => 0; public ContactPoint GetContact(int i) => default; }
    public struct ContactPoint { public Vector3 point => default; public Vector3 normal => default; }
    public enum CollisionFlags { None = 0, Sides = 1, Above = 2, Below = 4 }
    public class CharacterController : Collider
    {
        public CollisionFlags Move(Vector3 motion) => default;
        public bool isGrounded => true; public Vector3 velocity => default;
        public float height { get; set; } public float radius { get; set; } public Vector3 center { get; set; }
        public float stepOffset { get; set; } public float slopeLimit { get; set; } public float skinWidth { get; set; }
    }
    public class ControllerColliderHit { public Collider collider => throw null; public Vector3 normal => default; public Vector3 moveDirection => default; public Rigidbody rigidbody => throw null; }
    public enum ForceMode { Force, Acceleration, Impulse, VelocityChange }
    public enum RigidbodyInterpolation { None, Interpolate, Extrapolate }
    public struct JointSpring { public float spring; public float damper; public float targetPosition; }
    public struct JointLimits { public float min; public float max; public float bounciness; }
    public struct JointMotor { public float targetVelocity; public float force; public bool freeSpin; }
    public class Joint : Component
    {
        public Rigidbody connectedBody { get; set; } public float breakForce { get; set; } public float breakTorque { get; set; }
        public Vector3 anchor { get; set; } public Vector3 connectedAnchor { get; set; } public Vector3 axis { get; set; }
        public bool autoConfigureConnectedAnchor { get; set; } public bool enableCollision { get; set; } public bool enablePreprocessing { get; set; }
        public Vector3 currentForce => default; public Vector3 currentTorque => default;
    }
    public class HingeJoint : Joint
    {
        public bool useSpring { get; set; } public JointSpring spring { get; set; } public bool useLimits { get; set; } public JointLimits limits { get; set; }
        public bool useMotor { get; set; } public JointMotor motor { get; set; } public float angle => 0; public float velocity => 0;
    }
    public class SpringJoint : Joint { public float spring { get; set; } public float damper { get; set; } public float minDistance { get; set; } public float maxDistance { get; set; } }
    public class FixedJoint : Joint { }
    public class CharacterJoint : Joint { public bool enableProjection { get; set; } }
    public enum ConfigurableJointMotion { Locked, Limited, Free }
    public class ConfigurableJoint : Joint { public ConfigurableJointMotion xMotion { get; set; } public ConfigurableJointMotion yMotion { get; set; } public ConfigurableJointMotion zMotion { get; set; } public ConfigurableJointMotion angularXMotion { get; set; } public ConfigurableJointMotion angularYMotion { get; set; } public ConfigurableJointMotion angularZMotion { get; set; } public Quaternion targetRotation { get; set; } }
    public struct WheelFrictionCurve { public float extremumSlip { get; set; } public float extremumValue { get; set; } public float asymptoteSlip { get; set; } public float asymptoteValue { get; set; } public float stiffness { get; set; } }
    public struct WheelHit { public Vector3 point { get; set; } public Vector3 normal { get; set; } public Vector3 forwardDir { get; set; } public Vector3 sidewaysDir { get; set; } public float force { get; set; } public float forwardSlip { get; set; } public float sidewaysSlip { get; set; } public Collider collider { get; set; } }
    public class WheelCollider : Collider
    {
        public float motorTorque { get; set; } public float brakeTorque { get; set; } public float steerAngle { get; set; } public float radius { get; set; } public float suspensionDistance { get; set; } public float mass { get; set; } public float wheelDampingRate { get; set; }
        public float rpm => 0; public bool isGrounded => false; public float sprungMass => 0;
        public WheelFrictionCurve forwardFriction { get; set; } public WheelFrictionCurve sidewaysFriction { get; set; }
        public void GetWorldPose(out Vector3 pos, out Quaternion quat) { pos = default; quat = default; }
        public bool GetGroundHit(out WheelHit hit) { hit = default; return false; }
        public void ConfigureVehicleSubsteps(float speedThreshold, int stepsBelowThreshold, int stepsAboveThreshold) { }
    }
    public class Rigidbody : Component
    {
        public Vector3 linearVelocity { get; set; } public Vector3 angularVelocity { get; set; }
        public float mass { get; set; } public float linearDamping { get; set; } public bool isKinematic { get; set; } public bool useGravity { get; set; }
        public Vector3 position { get; set; } public Quaternion rotation { get; set; }
        public RigidbodyInterpolation interpolation { get; set; }
        public void AddForce(Vector3 force) { } public void AddForce(Vector3 force, ForceMode mode) { }
        public void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode) { }
        public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius) { }
        public void MovePosition(Vector3 position) { } public void MoveRotation(Quaternion rot) { }
        public float angularDamping { get; set; } public Vector3 centerOfMass { get; set; } public float maxAngularVelocity { get; set; }
        public CollisionDetectionMode collisionDetectionMode { get; set; } public RigidbodyConstraints constraints { get; set; }
        public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, float upwardsModifier, ForceMode mode = ForceMode.Force) { }
        public void AddTorque(Vector3 torque) { } public void AddTorque(Vector3 torque, ForceMode mode) { } public void AddRelativeForce(Vector3 force, ForceMode mode = ForceMode.Force) { }
        public void Sleep() { } public void WakeUp() { } public bool IsSleeping() => false; public Vector3 GetPointVelocity(Vector3 worldPoint) => default;
        public Vector3 worldCenterOfMass => default; public bool detectCollisions { get; set; }
    }
    public enum CollisionDetectionMode { Discrete, Continuous, ContinuousDynamic, ContinuousSpeculative }
    [System.Flags] public enum RigidbodyConstraints { None = 0, FreezePositionX = 2, FreezePositionY = 4, FreezePositionZ = 8, FreezeRotationX = 16, FreezeRotationY = 32, FreezeRotationZ = 64, FreezePosition = 14, FreezeRotation = 112, FreezeAll = 126 }
    public enum QueryTriggerInteraction { UseGlobal, Ignore, Collide }
    public static class Physics
    {
        public static Vector3 gravity { get; set; }
        public const int DefaultRaycastLayers = -5;
        public static bool Raycast(Vector3 origin, Vector3 direction) => false;
        public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) => false;
        public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) => false;
        public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction q) => false;
        public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo) { hitInfo = default; return false; }
        public static bool Raycast(Ray ray, out RaycastHit hitInfo) { hitInfo = default; return false; }
        public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) => null;
        public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask) => null;
        public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction q = QueryTriggerInteraction.UseGlobal) => 0;
        public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction q = QueryTriggerInteraction.UseGlobal) => 0;
        public static bool Linecast(Vector3 start, Vector3 end, int layerMask) => false;
        public static bool Linecast(Vector3 start, Vector3 end, int layerMask, QueryTriggerInteraction q) => false;
        public static bool Linecast(Vector3 start, Vector3 end) => false;
        public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction q) { hitInfo = default; return false; }
        public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask) { hitInfo = default; return false; }
        public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance, int layerMask) { hitInfo = default; return false; }
        public static bool CapsuleCast(Vector3 p1, Vector3 p2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { hitInfo = default; return false; }
        public static bool CapsuleCast(Vector3 p1, Vector3 p2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction q) { hitInfo = default; return false; }
        public static Collider[] OverlapSphere(Vector3 position, float radius) => null;
        public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction q) => null;
        public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction q) => 0;
        public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction q) => 0;
        public static RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction q) => null;
        public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask) => null;
        public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int layerMask, QueryTriggerInteraction q = QueryTriggerInteraction.UseGlobal) => 0;
        public static Collider[] OverlapCapsule(Vector3 p0, Vector3 p1, float radius, int layerMask) => null;
        public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction q = QueryTriggerInteraction.UseGlobal) => false;
        public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask) => false;
        public static void IgnoreCollision(Collider a, Collider b, bool ignore = true) { }
        public static void IgnoreLayerCollision(int layer1, int layer2, bool ignore = true) { }
        public static bool GetIgnoreLayerCollision(int layer1, int layer2) => false;
        public static void SyncTransforms() { }
        public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { hitInfo = default; return false; }
        public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { hitInfo = default; return false; }
        public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction q) { hitInfo = default; return false; }
        public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { hitInfo = default; return false; }
        public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask) { hitInfo = default; return false; }
        public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction q) { hitInfo = default; return false; }
        public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask) { hitInfo = default; return false; }
        public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask, QueryTriggerInteraction q) { hitInfo = default; return false; }
        public static bool CheckSphere(Vector3 position, float radius, int layerMask) => false;
        public static bool CheckSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction q) => false;
        public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { hitInfo = default; return false; }
        public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask) => null;
        public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask) => 0;
    }

    public class Camera : Behaviour
    {
        public static Camera main => throw null;
        public float fieldOfView { get; set; } public float nearClipPlane { get; set; }
        public Ray ScreenPointToRay(Vector3 pos) => default;
        public Vector3 WorldToViewportPoint(Vector3 position) => default; public Vector3 ViewportToWorldPoint(Vector3 position) => default; public Vector3 ScreenToWorldPoint(Vector3 position) => default;
        public Ray ViewportPointToRay(Vector3 pos) => default;
        public Vector3 WorldToScreenPoint(Vector3 position) => default;
        public bool orthographic { get; set; } public float orthographicSize { get; set; } public int cullingMask { get; set; } public RenderTexture targetTexture { get; set; } public float depth { get; set; } public float farClipPlane { get; set; } public float aspect { get; set; } public Color backgroundColor { get; set; } public int pixelWidth => 0; public int pixelHeight => 0; public void Render() { }
    }
    public class Light : Behaviour { public float intensity { get; set; } public Color color { get; set; } public float range { get; set; } public float spotAngle { get; set; } public LightType type { get; set; }
        public LightShadows shadows { get; set; } public float shadowStrength { get; set; } public float colorTemperature { get; set; } public float bounceIntensity { get; set; } public int cullingMask { get; set; } }
    public enum LightType { Spot, Directional, Point, Rectangle, Disc }
    public enum LightShadows { None, Hard, Soft }
    [System.Serializable] public class Gradient { public Color Evaluate(float time) => default; }
    [System.Serializable] public class AnimationCurve { public AnimationCurve(params Keyframe[] keys) { } public float Evaluate(float time) => 0; public static AnimationCurve Linear(float t0, float v0, float t1, float v1) => null; public static AnimationCurve EaseInOut(float t0, float v0, float t1, float v1) => null; public static AnimationCurve Constant(float t0, float t1, float v) => null; public Keyframe[] keys { get; set; } }
    public struct Keyframe { public Keyframe(float time, float value) { this.time = time; this.value = value; } public float time; public float value; }
    public static class RenderSettings { public static Color ambientLight { get; set; } public static Color ambientSkyColor { get; set; } public static Color ambientEquatorColor { get; set; } public static Color ambientGroundColor { get; set; } public static float ambientIntensity { get; set; }
        public static bool fog { get; set; } public static Color fogColor { get; set; } public static float fogDensity { get; set; } public static float fogStartDistance { get; set; } public static float fogEndDistance { get; set; }
        public static Material skybox { get; set; } public static FogMode fogMode { get; set; } public static Light sun { get; set; } public static float reflectionIntensity { get; set; } }
    public enum FogMode { Linear = 1, Exponential, ExponentialSquared }
    [System.AttributeUsage(System.AttributeTargets.Class)] public sealed class ExecuteAlways : System.Attribute { }
    public static class DynamicGI { public static void UpdateEnvironment() { } }
    public sealed class ColorUsageAttribute : System.Attribute { public ColorUsageAttribute(bool showAlpha) { } public ColorUsageAttribute(bool showAlpha, bool hdr) { } }
    public sealed class GradientUsageAttribute : System.Attribute { public GradientUsageAttribute(bool hdr) { } }
    public enum RigidbodyType2D { Dynamic, Kinematic, Static }
    public enum ForceMode2D { Force, Impulse }
    public enum RigidbodyInterpolation2D { None, Interpolate, Extrapolate }
    public enum CollisionDetectionMode2D { Discrete, Continuous }
    public class Rigidbody2D : Component
    {
        public Vector2 linearVelocity { get; set; } public float angularVelocity { get; set; } public float gravityScale { get; set; } public float mass { get; set; } public float linearDamping { get; set; }
        public RigidbodyType2D bodyType { get; set; } public bool simulated { get; set; } public bool freezeRotation { get; set; } public Vector2 position { get; set; } public float rotation { get; set; }
        public RigidbodyInterpolation2D interpolation { get; set; } public CollisionDetectionMode2D collisionDetectionMode { get; set; }
        public void AddForce(Vector2 force) { } public void AddForce(Vector2 force, ForceMode2D mode) { } public void MovePosition(Vector2 position) { } public void Sleep() { } public void WakeUp() { }
    }
    public class Collider2D : Behaviour { public bool isTrigger { get; set; } public Bounds bounds => default; public Rigidbody2D attachedRigidbody => null; public Vector2 offset { get; set; } public bool OverlapPoint(Vector2 point) => false; public Vector2 ClosestPoint(Vector2 position) => default; }
    public class BoxCollider2D : Collider2D { public Vector2 size { get; set; } public float edgeRadius { get; set; } }
    public class CircleCollider2D : Collider2D { public float radius { get; set; } }
    public class CapsuleCollider2D : Collider2D { public Vector2 size { get; set; } }
    public class CompositeCollider2D : Collider2D { }
    public class PlatformEffector2D : Behaviour { public float surfaceArc { get; set; } public bool useOneWay { get; set; } public float rotationalOffset { get; set; } }
    public struct RaycastHit2D { public Vector2 point => default; public Vector2 normal => default; public float distance => 0; public Collider2D collider => null; public Transform transform => null; public static implicit operator bool(RaycastHit2D h) => false; }
    public struct ContactPoint2D { public Vector2 point => default; public Vector2 normal => default; public Collider2D collider => null; public Collider2D otherCollider => null; }
    public class Collision2D { public Collider2D collider => null; public Collider2D otherCollider => null; public GameObject gameObject => null; public Transform transform => null; public Rigidbody2D rigidbody => null; public Vector2 relativeVelocity => default; public int contactCount => 0; public ContactPoint2D GetContact(int index) => default; }
    public static class Physics2D
    {
        public static Vector2 gravity { get; set; }
        public static Collider2D OverlapBox(Vector2 point, Vector2 size, float angle, int layerMask) => null;
        public static Collider2D OverlapCircle(Vector2 point, float radius, int layerMask) => null;
        public static Collider2D OverlapCircle(Vector2 point, float radius) => null;
        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) => default;
        public static RaycastHit2D BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, int layerMask) => default;
        public static void IgnoreCollision(Collider2D a, Collider2D b, bool ignore = true) { }
        public static void IgnoreLayerCollision(int a, int b, bool ignore = true) { }
    }
    public class SpriteRenderer : Renderer { public Sprite sprite { get; set; } public bool flipX { get; set; } public bool flipY { get; set; } public Color color { get; set; } }
    public class Renderer : Component { public bool enabled { get; set; } public Material material { get; set; } public Material sharedMaterial { get; set; } public Material[] materials { get; set; } public Material[] sharedMaterials { get; set; }
        public Bounds bounds => default; public bool isVisible => true; public UnityEngine.Rendering.ShadowCastingMode shadowCastingMode { get; set; } public bool receiveShadows { get; set; }
        public void SetPropertyBlock(MaterialPropertyBlock properties) { } public void GetPropertyBlock(MaterialPropertyBlock properties) { } }
    public sealed class MaterialPropertyBlock { public void SetColor(int id, Color c) { } public void SetColor(string n, Color c) { } public void SetFloat(int id, float v) { } public void SetFloat(string n, float v) { } public void SetVector(int id, Vector4 v) { } public void Clear() { } }
    public sealed class Shader : Object { public static int PropertyToID(string name) => 0; public static Shader Find(string name) => null; public static void SetGlobalFloat(int id, float v) { } public static void SetGlobalColor(int id, Color c) { } public static void SetGlobalVector(int id, Vector4 v) { } public static void SetGlobalVector(string name, Vector4 v) { } public static void SetGlobalFloat(string name, float v) { } }
    public class Texture : Object { public int width => 0; public int height => 0; }
    public class Texture2D : Texture { public static Texture2D whiteTexture => null; public static Texture2D blackTexture => null; public Texture2D(int w, int h) { } public void SetPixel(int x, int y, Color c) { } public Color GetPixel(int x, int y) => default; public void Apply() { } }
    public class Sprite : Object { public Texture2D texture => null; public Rect rect => default; }
    public class RenderTexture : Texture { public RenderTexture(int w, int h, int d) { } }
    public sealed class Mesh : Object { public Mesh() { } public string name { get; set; } public Vector3[] vertices { get; set; } public int[] triangles { get; set; } public Vector2[] uv { get; set; } public Color[] colors { get; set; } public Bounds bounds => default; public void RecalculateNormals() { } public void RecalculateBounds() { } public void RecalculateTangents() { } public void Clear() { } public UnityEngine.Rendering.IndexFormat indexFormat { get; set; } public void SetVertices(System.Collections.Generic.List<Vector3> v) { } public void SetTriangles(System.Collections.Generic.List<int> t, int submesh) { } public void SetUVs(int channel, System.Collections.Generic.List<Vector2> uvs) { } public void SetColors(System.Collections.Generic.List<Color> c) { } public void MarkDynamic() { } }
    public sealed class MeshFilter : Component { public Mesh mesh { get; set; } public Mesh sharedMesh { get; set; } }
    public struct Color32 { public byte r, g, b, a; public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; } public static implicit operator Color32(Color c) => default; public static implicit operator Color(Color32 c) => default; }
    public struct Vector4 { public float x, y, z, w; public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } }
    public class MeshRenderer : Renderer { }
    public class SkinnedMeshRenderer : Renderer { }
    public class Material : Object { public Material(Material source) { } public Material(Shader shader) { } public Color color { get; set; } public Shader shader { get; set; } public Texture mainTexture { get; set; }
        public void SetColor(string n, Color c) { } public void SetColor(int id, Color c) { } public void SetFloat(string n, float v) { } public void SetFloat(int id, float v) { }
        public Color GetColor(string n) => default; public Color GetColor(int id) => default; public float GetFloat(string n) => 0; public float GetFloat(int id) => 0;
        public void SetTexture(string n, Texture t) { } public void SetTexture(int id, Texture t) { } public void SetVector(int id, Vector4 v) { }
        public bool HasProperty(string n) => true; public bool HasProperty(int id) => true; public void EnableKeyword(string k) { } public void DisableKeyword(string k) { } }
    public class LineRenderer : Renderer
    {
        public int positionCount { get; set; } public float startWidth { get; set; } public float endWidth { get; set; }
        public void SetPosition(int index, Vector3 position) { } public void SetPositions(Vector3[] positions) { }
        public bool useWorldSpace { get; set; } public float widthMultiplier { get; set; } public Color startColor { get; set; } public Color endColor { get; set; } public Vector3 GetPosition(int index) => default;
    }
    public class TrailRenderer : Renderer { public void Clear() { } public bool emitting { get; set; } public float time { get; set; } }
    public class ParticleSystem : Component
    {
        public void Play() { } public void Play(bool withChildren) { } public void Stop() { } public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting) { }
        public bool IsAlive() => false; public bool IsAlive(bool withChildren) => false;
        public void Emit(int count) { } public void Emit(EmitParams emitParams, int count) { } public void Clear() { } public void Clear(bool withChildren) { } public void Pause() { }
        public bool isPlaying => false; public bool isStopped => true; public bool isEmitting => false; public float time { get; set; } public int particleCount => 0;
        public MainModule main => default; public EmissionModule emission => default;
        public struct EmitParams { public Vector3 position { get; set; } public Vector3 velocity { get; set; } public Color32 startColor { get; set; } public float startSize { get; set; } public float startLifetime { get; set; } public bool applyShapeToPosition { get; set; } }
        public struct MainModule { public MinMaxCurve startLifetime { get; set; } public MinMaxCurve gravityModifier { get; set; } public float duration { get; set; } public bool loop { get; set; } public MinMaxGradient startColor { get; set; } public MinMaxCurve startSize { get; set; } public MinMaxCurve startSpeed { get; set; } public ParticleSystemStopAction stopAction { get; set; } public float simulationSpeed { get; set; } }
        public struct EmissionModule { public bool enabled { get; set; } public MinMaxCurve rateOverTime { get; set; } }
        public struct MinMaxGradient { public MinMaxGradient(Color c) { } public static implicit operator MinMaxGradient(Color c) => default; }
        public struct MinMaxCurve { public MinMaxCurve(float c) : this() { constant = c; } public MinMaxCurve(float min, float max) : this() { constant = max; } public float constantMin { get; set; } public float constantMax { get; set; } public float curveMultiplier { get; set; } public static implicit operator MinMaxCurve(float c) => default; public float constant { get; set; } }
    }
    public struct ParticleCollisionEvent { public Vector3 intersection => default; public Vector3 normal => default; public Vector3 velocity => default; public Component colliderComponent => null; }
    public static class ParticlePhysicsExtensions { public static int GetCollisionEvents(this ParticleSystem ps, GameObject go, System.Collections.Generic.List<ParticleCollisionEvent> events) => 0; public static int GetSafeCollisionEventSize(this ParticleSystem ps) => 0; }
    public enum ParticleSystemStopBehavior { StopEmittingAndClear, StopEmitting }
    public enum ParticleSystemStopAction { None, Disable, Destroy, Callback }

    public class AudioClip : Object { public float length => 0; }
    public class AudioSource : Behaviour
    {
        public AudioClip clip { get; set; } public float volume { get; set; } public float pitch { get; set; } public bool loop { get; set; }
        public bool isPlaying => false; public bool ignoreListenerPause { get; set; } public float spatialBlend { get; set; } public Audio.AudioMixerGroup outputAudioMixerGroup { get; set; }
        public void Play() { } public void Stop() { } public void Pause() { } public void PlayOneShot(AudioClip clip) { } public void PlayOneShot(AudioClip clip, float volumeScale) { }
        public static void PlayClipAtPoint(AudioClip clip, Vector3 position) { } public static void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume) { }
        public float minDistance { get; set; } public float maxDistance { get; set; } public AudioRolloffMode rolloffMode { get; set; } public float time { get; set; } public int priority { get; set; }
        public bool playOnAwake { get; set; } public bool mute { get; set; } public void PlayDelayed(float delay) { } public void PlayScheduled(double time) { } public void UnPause() { } public float dopplerLevel { get; set; } public float spread { get; set; }
    }
    public enum AudioRolloffMode { Logarithmic, Linear, Custom }
    public class AudioListener : Behaviour { public static float volume { get; set; } public static bool pause { get; set; } }

    public enum AvatarIKGoal { LeftFoot, RightFoot, LeftHand, RightHand }
    public enum HumanBodyBones { Hips, Spine, Chest, UpperChest, Neck, Head, LeftShoulder, RightShoulder, LeftUpperArm, RightUpperArm, LeftLowerArm, RightLowerArm, LeftHand, RightHand }
    public class RuntimeAnimatorController : Object { }
    public class Avatar : Object { public bool isHuman => true; }
    public struct AnimatorStateInfo { public bool IsName(string name) => false; public float normalizedTime => 0; public int shortNameHash => 0; public bool IsTag(string tag) => false; }
    public class Animator : Behaviour
    {
        public static int StringToHash(string name) => 0;
        public void SetFloat(int id, float value) { } public void SetFloat(string name, float value) { }
        public void SetFloat(int id, float value, float dampTime, float deltaTime) { } public void SetFloat(string name, float value, float dampTime, float deltaTime) { }
        public float GetFloat(int id) => 0; public float GetFloat(string name) => 0;
        public void SetBool(int id, bool value) { } public void SetBool(string name, bool value) { }
        public bool GetBool(int id) => false;
        public void SetInteger(int id, int value) { } public void SetInteger(string name, int value) { }
        public void SetTrigger(int id) { } public void SetTrigger(string name) { }
        public void ResetTrigger(int id) { } public void ResetTrigger(string name) { }
        public void SetLayerWeight(int layerIndex, float weight) { } public float GetLayerWeight(int layerIndex) => 0; public int GetLayerIndex(string layerName) => 0;
        public void CrossFade(string stateName, float normalizedTransitionDuration) { } public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration) { }
        public void Rebind() { } public void Update(float deltaTime) { } public void WriteDefaultValues() { }
        public void Play(string stateName) { }
        public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex) => default;
        public Transform GetBoneTransform(HumanBodyBones humanBoneId) => throw null;
        public bool applyRootMotion { get; set; } public Vector3 deltaPosition => default; public Quaternion deltaRotation => default;
        public RuntimeAnimatorController runtimeAnimatorController { get; set; } public Avatar avatar { get; set; } public float speed { get; set; }
        public void SetIKPositionWeight(AvatarIKGoal goal, float value) { } public void SetIKRotationWeight(AvatarIKGoal goal, float value) { }
        public void SetIKPosition(AvatarIKGoal goal, Vector3 goalPosition) { } public void SetIKRotation(AvatarIKGoal goal, Quaternion goalRotation) { }
        public void SetLookAtWeight(float weight) { } public void SetLookAtPosition(Vector3 lookAtPosition) { }
        public void SetLookAtWeight(float weight, float bodyWeight, float headWeight = 1f, float eyesWeight = 0f, float clampWeight = 0.5f) { }
        public Vector3 GetIKPosition(AvatarIKGoal goal) => default; public Quaternion GetIKRotation(AvatarIKGoal goal) => default;
        public Vector3 bodyPosition { get; set; } public Quaternion bodyRotation { get; set; } public Vector3 rootPosition { get; set; } public Quaternion rootRotation { get; set; }
        public float humanScale => 1f; public float leftFeetBottomHeight => 0f; public float rightFeetBottomHeight => 0f; public bool isHuman => true;
        public Vector3 velocity => default; public Vector3 angularVelocity => default; public bool IsInTransition(int layerIndex) => false;
        public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex) => default;
        public AnimatorUpdateMode updateMode { get; set; } public AnimatorCullingMode cullingMode { get; set; }
        public void MatchTarget(Vector3 matchPosition, Quaternion matchRotation, AvatarTarget targetBodyPart, MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime = 1f) { }
        public bool isMatchingTarget => false; public void InterruptMatchTarget(bool completeMatch = true) { }
        public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration) { } public void Play(int stateNameHash, int layer = -1, float normalizedTime = float.NegativeInfinity) { }
    }
    public enum AnimatorUpdateMode { Normal, Fixed, UnscaledTime }
    public enum AnimatorCullingMode { AlwaysAnimate, CullUpdateTransforms, CullCompletely }
    public enum AvatarTarget { Root, Body, LeftFoot, RightFoot, LeftHand, RightHand }
    public struct MatchTargetWeightMask { public MatchTargetWeightMask(Vector3 positionXYZWeight, float rotationWeight) { } }
    public class AnimationClip : Object { public float length => 0; }
    public struct AnimatorClipInfo { public AnimationClip clip => null; public float weight => 0; }
    public sealed class AnimationEvent { public string stringParameter; public float floatParameter; public int intParameter; public AnimatorClipInfo animatorClipInfo => default; }

    public class ScriptableObject : Object { public static T CreateInstance<T>() where T : ScriptableObject => throw null; }
    public enum LogType { Error, Assert, Warning, Log, Exception }

    [AttributeUsage(AttributeTargets.Field)] public sealed class SerializeField : Attribute { }
    [AttributeUsage(AttributeTargets.Field)] public sealed class HideInInspector : Attribute { }
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)] public sealed class HeaderAttribute : Attribute { public HeaderAttribute(string header) { } }
    [AttributeUsage(AttributeTargets.Field)] public sealed class TooltipAttribute : Attribute { public TooltipAttribute(string tooltip) { } }
    [AttributeUsage(AttributeTargets.Field)] public sealed class RangeAttribute : Attribute { public RangeAttribute(float min, float max) { } }
    [AttributeUsage(AttributeTargets.Field)] public sealed class MinAttribute : Attribute { public MinAttribute(float min) { } }
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)] public sealed class SpaceAttribute : Attribute { public SpaceAttribute() { } public SpaceAttribute(float height) { } }
    [AttributeUsage(AttributeTargets.Field)] public sealed class TextAreaAttribute : Attribute { public TextAreaAttribute() { } public TextAreaAttribute(int minLines, int maxLines) { } }
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)] public sealed class RequireComponent : Attribute { public RequireComponent(Type t) { } public RequireComponent(Type t, Type t2) { } public RequireComponent(Type t, Type t2, Type t3) { } }
    [AttributeUsage(AttributeTargets.Class)] public sealed class DisallowMultipleComponent : Attribute { }
    [AttributeUsage(AttributeTargets.Class)] public sealed class AddComponentMenu : Attribute { public AddComponentMenu(string menuName) { } }
    [AttributeUsage(AttributeTargets.Class)] public sealed class CreateAssetMenuAttribute : Attribute { public string fileName { get; set; } public string menuName { get; set; } public int order { get; set; } }
    [AttributeUsage(AttributeTargets.Class)] public sealed class DefaultExecutionOrder : Attribute { public DefaultExecutionOrder(int order) { } }
    [AttributeUsage(AttributeTargets.Method)] public sealed class ContextMenu : Attribute { public ContextMenu(string itemName) { } }
    public static class RectTransformUtility { public static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector2 localPoint) { localPoint = default; return false; } public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam) => false; }
    public class RectTransform : Transform { public Vector2 anchoredPosition { get; set; } public Vector2 sizeDelta { get; set; } public Vector2 pivot { get; set; } public Vector2 anchorMin { get; set; } public Vector2 anchorMax { get; set; } public Vector2 offsetMin { get; set; } public Vector2 offsetMax { get; set; } public Rect rect => default; }
    public class CanvasGroup : Behaviour { public float alpha { get; set; } public bool interactable { get; set; } public bool blocksRaycasts { get; set; } }
    public enum RenderMode { ScreenSpaceOverlay, ScreenSpaceCamera, WorldSpace }
    public class Canvas : Behaviour { public float scaleFactor { get; set; } public RenderMode renderMode { get; set; } public Camera worldCamera { get; set; } public int sortingOrder { get; set; } }
    public static class JsonUtility { public static string ToJson(object obj) => ""; public static string ToJson(object obj, bool pretty) => ""; public static T FromJson<T>(string json) => default; }
    public struct Vector2Int { public int x, y; public Vector2Int(int x, int y) { this.x = x; this.y = y; } public static Vector2Int zero => default; public int sqrMagnitude => x * x + y * y; public static Vector2Int operator +(Vector2Int a, Vector2Int b) => default; public static Vector2Int operator -(Vector2Int a, Vector2Int b) => default; public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y; public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b); public override bool Equals(object o) => o is Vector2Int v && v == this; public override int GetHashCode() => x ^ y; public static implicit operator Vector2(Vector2Int v) => default; }
    public struct RectInt { public int x, y, width, height; public RectInt(int x, int y, int width, int height) { this.x = x; this.y = y; this.width = width; this.height = height; } public int xMin => x; public int yMin => y; public int xMax => x + width; public int yMax => y + height; public Vector2Int center => new Vector2Int(x + width / 2, y + height / 2); public bool Overlaps(RectInt other) => x < other.xMax && xMax > other.x && y < other.yMax && yMax > other.y; public bool Contains(Vector2Int p) => p.x >= x && p.x < xMax && p.y >= y && p.y < yMax; }
    public struct Vector3Int { public int x, y, z; public Vector3Int(int x, int y, int z) { this.x = x; this.y = y; this.z = z; } public Vector3Int(int x, int y) { this.x = x; this.y = y; z = 0; } public static Vector3Int zero => default; public static Vector3Int up => default; public static Vector3Int down => default; public static Vector3Int left => default; public static Vector3Int right => default; public static Vector3Int operator +(Vector3Int a, Vector3Int b) => default; public static Vector3Int operator -(Vector3Int a, Vector3Int b) => default; public static implicit operator Vector3(Vector3Int v) => default; public static bool operator ==(Vector3Int a, Vector3Int b) => true; public static bool operator !=(Vector3Int a, Vector3Int b) => false; public override bool Equals(object o) => true; public override int GetHashCode() => 0; }
    public static class Resources { public static T Load<T>(string path) where T : Object => null; public static Object Load(string path) => null; public static AsyncOperation UnloadUnusedAssets() => null; }
    public class TerrainLayer : Object { }
    public class TerrainData : Object { public Vector3 size { get; set; } public int alphamapResolution { get; set; } public int alphamapLayers => 0; public int alphamapWidth => 0; public int alphamapHeight => 0; public int heightmapResolution { get; set; } public TerrainLayer[] terrainLayers { get; set; } public float GetInterpolatedHeight(float x, float y) => 0; public float GetSteepness(float x, float y) => 0; public Vector3 GetInterpolatedNormal(float x, float y) => default; public float[,,] GetAlphamaps(int x, int y, int w, int h) => null; public void SetAlphamaps(int x, int y, float[,,] map) { } public float[,] GetHeights(int x, int y, int w, int h) => null; public void SetHeights(int x, int y, float[,] h) { } }
    public class Terrain : Behaviour { public static Terrain activeTerrain => null; public TerrainData terrainData { get; set; } public float SampleHeight(Vector3 worldPosition) => 0; public Vector3 GetPosition() => default; }
    public struct Matrix4x4 { public static Matrix4x4 identity => default; public static Matrix4x4 TRS(Vector3 p, Quaternion q, Vector3 s) => default; public Vector3 MultiplyPoint3x4(Vector3 p) => default; }
    public enum RuntimeInitializeLoadType { AfterSceneLoad, BeforeSceneLoad, AfterAssembliesLoaded, BeforeSplashScreen, SubsystemRegistration }
    [System.AttributeUsage(System.AttributeTargets.Method)] public sealed class RuntimeInitializeOnLoadMethodAttribute : System.Attribute { public RuntimeInitializeOnLoadMethodAttribute() { } public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
}

namespace UnityEngine.Events
{
    public class UnityEventBase { public void RemoveAllListeners() { } }
    public class UnityEvent : UnityEventBase { public void AddListener(UnityEngine.Events.UnityAction call) { } public void RemoveListener(UnityAction call) { } public void Invoke() { } }
    public class UnityEvent<T0> : UnityEventBase { public void AddListener(UnityAction<T0> call) { } public void RemoveListener(UnityAction<T0> call) { } public void Invoke(T0 arg0) { } }
    public class UnityEvent<T0, T1> : UnityEventBase { public void AddListener(UnityAction<T0, T1> call) { } public void RemoveListener(UnityAction<T0, T1> call) { } public void Invoke(T0 arg0, T1 arg1) { } }
    public delegate void UnityAction();
    public delegate void UnityAction<T0>(T0 arg0);
    public delegate void UnityAction<T0, T1>(T0 arg0, T1 arg1);
}

namespace UnityEngine.Audio
{
    public class AudioMixer : UnityEngine.Object { public bool SetFloat(string name, float value) => true; public bool GetFloat(string name, out float value) { value = 0; return true; } public bool ClearFloat(string name) => true; public AudioMixerSnapshot FindSnapshot(string name) => null; public AudioMixerGroup[] FindMatchingGroups(string subPath) => null; }
    public class AudioMixerSnapshot : UnityEngine.Object { public void TransitionTo(float timeToReach) { } }
    public class AudioMixerGroup : UnityEngine.Object { }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene { public string name => ""; public int buildIndex => 0; public bool isLoaded => true; public bool IsValid() => true; public UnityEngine.GameObject[] GetRootGameObjects() => null; }
    public enum LoadSceneMode { Single, Additive }
    public static class SceneManager
    {
        public static void LoadScene(string sceneName) { } public static void LoadScene(int sceneBuildIndex) { }
        public static void LoadScene(string sceneName, LoadSceneMode mode) { }
        public static UnityEngine.AsyncOperation LoadSceneAsync(string sceneName) => null; public static UnityEngine.AsyncOperation LoadSceneAsync(int sceneBuildIndex) => null;
        public static UnityEngine.AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode) => null;
        public static Scene GetActiveScene() => default;
        public static int sceneCountInBuildSettings => 0;
        public static UnityEngine.AsyncOperation UnloadSceneAsync(string sceneName) => null; public static UnityEngine.AsyncOperation UnloadSceneAsync(Scene scene) => null;
        public static Scene GetSceneByName(string name) => default; public static bool SetActiveScene(Scene scene) => true; public static int sceneCount => 0; public static Scene GetSceneAt(int index) => default;
        public static event System.Action<Scene, LoadSceneMode> sceneLoaded; public static event System.Action<Scene> sceneUnloaded; public static event System.Action<Scene, Scene> activeSceneChanged;
        static void Touch() { sceneLoaded?.Invoke(default, default); sceneUnloaded?.Invoke(default); activeSceneChanged?.Invoke(default, default); }
    }
}

namespace UnityEngine.AI
{
    public enum ObstacleAvoidanceType { NoObstacleAvoidance, LowQualityObstacleAvoidance, MedQualityObstacleAvoidance, GoodQualityObstacleAvoidance, HighQualityObstacleAvoidance }
    public enum NavMeshPathStatus { PathComplete, PathPartial, PathInvalid }
    public class NavMeshPath { public NavMeshPathStatus status => default; public Vector3[] corners => null; public int GetCornersNonAlloc(Vector3[] results) => 0; public void ClearCorners() { } }
    public class NavMeshAgent : Behaviour
    {
        public bool SetDestination(Vector3 target) => true;
        public Vector3 destination { get; set; } public float remainingDistance => 0; public bool pathPending => false; public bool hasPath => false;
        public float stoppingDistance { get; set; } public float speed { get; set; } public float angularSpeed { get; set; } public float acceleration { get; set; }
        public bool isStopped { get; set; } public bool updateRotation { get; set; } public bool updatePosition { get; set; } public Vector3 velocity { get; set; } public Vector3 desiredVelocity => default;
        public bool isOnNavMesh => true; public NavMeshPathStatus pathStatus => default;
        public void ResetPath() { } public bool Warp(Vector3 newPosition) => true;
        public bool CalculatePath(Vector3 targetPosition, NavMeshPath path) => true;
        public bool autoTraverseOffMeshLink { get; set; } public bool isOnOffMeshLink => false; public OffMeshLinkData currentOffMeshLinkData => default; public OffMeshLinkData nextOffMeshLinkData => default;
        public void CompleteOffMeshLink() { } public void SetAreaCost(int areaIndex, float areaCost) { } public float GetAreaCost(int areaIndex) => 0; public int areaMask { get; set; }
        public int avoidancePriority { get; set; } public ObstacleAvoidanceType obstacleAvoidanceType { get; set; } public float radius { get; set; } public float height { get; set; } public int agentTypeID { get; set; }
        public Vector3 nextPosition { get; set; } public NavMeshPath path { get; set; } public bool SetPath(NavMeshPath path) => true; public float baseOffset { get; set; } public void Move(Vector3 offset) { } public bool isPathStale => false;
        public Vector3 steeringTarget => default; public bool autoRepath { get; set; } public bool autoBraking { get; set; }
    }
    public enum OffMeshLinkType { LinkTypeManual, LinkTypeDropDown, LinkTypeJumpAcross }
    public struct OffMeshLinkData { public Vector3 startPos => default; public Vector3 endPos => default; public bool valid => false; public bool activated => false; public OffMeshLinkType linkType => default; public Object owner => null; }
    public enum NavMeshObstacleShape { Capsule, Box }
    public class NavMeshObstacle : Behaviour { public bool carving { get; set; } public bool carveOnlyStationary { get; set; } public float carvingMoveThreshold { get; set; } public float carvingTimeToStationary { get; set; } public NavMeshObstacleShape shape { get; set; } public Vector3 size { get; set; } public Vector3 center { get; set; } public float radius { get; set; } public float height { get; set; } public Vector3 velocity { get; set; } }
    public struct NavMeshHit { public Vector3 position => default; public Vector3 normal => default; public bool hit => false; public float distance => 0; public int mask => 0; }
    public class NavMeshData : Object { }
    public static class NavMesh
    {
        public const int AllAreas = -1;
        public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { hit = default; return false; }
        public static bool CalculatePath(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) => false;
        public static int GetAreaFromName(string areaName) => 0; public static float GetAreaCost(int areaIndex) => 0; public static void SetAreaCost(int areaIndex, float cost) { }
        public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask) { hit = default; return false; }
        public static bool FindClosestEdge(Vector3 sourcePosition, out NavMeshHit hit, int areaMask) { hit = default; return false; }
    }
}

namespace Unity.AI.Navigation
{
    using UnityEngine;
    public class NavMeshSurface : Behaviour { public void BuildNavMesh() { } public AsyncOperation UpdateNavMesh(UnityEngine.AI.NavMeshData data) => null; public UnityEngine.AI.NavMeshData navMeshData { get; set; } public int agentTypeID { get; set; } public void RemoveData() { } public void AddData() { } }
    public class NavMeshLink : Behaviour { public Vector3 startPoint { get; set; } public Vector3 endPoint { get; set; } public float width { get; set; } public bool bidirectional { get; set; } public int area { get; set; } public float costModifier { get; set; } public void UpdateLink() { } public Transform startTransform { get; set; } public Transform endTransform { get; set; } public bool activated { get; set; } }
    public class NavMeshModifier : Behaviour { public bool overrideArea { get; set; } public int area { get; set; } public bool ignoreFromBuild { get; set; } }
    public class NavMeshModifierVolume : Behaviour { public int area { get; set; } public Vector3 size { get; set; } public Vector3 center { get; set; } }
}

namespace UnityEngine.UI
{
    public class Selectable : UnityEngine.Behaviour { public bool interactable { get; set; } public void Select() { } }
    public class Button : Selectable { public ButtonClickedEvent onClick { get; set; } public class ButtonClickedEvent : UnityEngine.Events.UnityEvent { } }
    public class Slider : Selectable
    {
        public float value { get; set; } public float minValue { get; set; } public float maxValue { get; set; } public bool wholeNumbers { get; set; }
        public SliderEvent onValueChanged { get; set; } public void SetValueWithoutNotify(float input) { }
        public class SliderEvent : UnityEngine.Events.UnityEvent<float> { }
    }
    public class Toggle : Selectable { public bool isOn { get; set; } public ToggleEvent onValueChanged { get; set; } public void SetIsOnWithoutNotify(bool v) { } public class ToggleEvent : UnityEngine.Events.UnityEvent<bool> { } }
    public class Graphic : UnityEngine.Behaviour { public UnityEngine.Color color { get; set; } public bool raycastTarget { get; set; } public UnityEngine.RectTransform rectTransform => null; public void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { } }
    public class Image : Graphic { public float fillAmount { get; set; } public UnityEngine.Sprite sprite { get; set; } }
    public class RawImage : Graphic { public UnityEngine.Texture texture { get; set; } public UnityEngine.Rect uvRect { get; set; } }
}

namespace UnityEngine.EventSystems
{
    public class EventSystem : UnityEngine.Behaviour { public static EventSystem current => null; public void SetSelectedGameObject(UnityEngine.GameObject selected) { } public UnityEngine.GameObject currentSelectedGameObject => null; }
    public class BaseEventData { }
    public class PointerEventData : BaseEventData { public enum InputButton { Left, Right, Middle } public InputButton button => default; public int pointerId => 0; public UnityEngine.Camera pressEventCamera => null; public UnityEngine.Vector2 position => default; public UnityEngine.Vector2 delta => default; public UnityEngine.GameObject pointerDrag { get; set; } public UnityEngine.GameObject pointerEnter => null; public int clickCount => 0; }
    public interface IBeginDragHandler : IEventSystemHandler { void OnBeginDrag(PointerEventData eventData); }
    public interface IDragHandler : IEventSystemHandler { void OnDrag(PointerEventData eventData); }
    public interface IEndDragHandler : IEventSystemHandler { void OnEndDrag(PointerEventData eventData); }
    public interface IDropHandler : IEventSystemHandler { void OnDrop(PointerEventData eventData); }
    public interface IPointerDownHandler : IEventSystemHandler { void OnPointerDown(PointerEventData eventData); }
    public interface IPointerUpHandler : IEventSystemHandler { void OnPointerUp(PointerEventData eventData); }
    public interface IEventSystemHandler { }
    public interface ISelectHandler : IEventSystemHandler { void OnSelect(BaseEventData eventData); }
    public interface IDeselectHandler : IEventSystemHandler { void OnDeselect(BaseEventData eventData); }
    public interface ISubmitHandler : IEventSystemHandler { void OnSubmit(BaseEventData eventData); }
    public interface IPointerEnterHandler : IEventSystemHandler { void OnPointerEnter(PointerEventData eventData); }
    public interface IPointerExitHandler : IEventSystemHandler { void OnPointerExit(PointerEventData eventData); }
    public interface IPointerClickHandler : IEventSystemHandler { void OnPointerClick(PointerEventData eventData); }
}

namespace TMPro
{
    public class TMP_InputField : UnityEngine.Behaviour { public string text { get; set; } public bool interactable { get; set; } }
    public class TMP_Text : UnityEngine.Behaviour { public int maxVisibleCharacters { get; set; } public float fontSize { get; set; } public UnityEngine.RectTransform rectTransform => null; public string text { get; set; } public UnityEngine.Color color { get; set; } public void SetText(string text) { } public void SetText(string format, float a) { } public void SetText(string format, float a, float b) { } public void SetText(string format, float a, float b, float c) { } public void SetText(System.Text.StringBuilder sb) { } }
    public class TextMeshProUGUI : TMP_Text { }
    public class TMP_Dropdown : UnityEngine.UI.Selectable
    {
        public int value { get; set; } public System.Collections.Generic.List<OptionData> options { get; set; }
        public void ClearOptions() { } public void AddOptions(System.Collections.Generic.List<string> options) { } public void RefreshShownValue() { } public void SetValueWithoutNotify(int v) { }
        public DropdownEvent onValueChanged { get; set; }
        public class OptionData { public string text; }
        public class DropdownEvent : UnityEngine.Events.UnityEvent<int> { }
    }
}

namespace UnityEngine.InputSystem
{
    public enum InputActionPhase { Disabled, Waiting, Started, Performed, Canceled }
    public sealed class InputAction
    {
        public string name => "";
        public TValue ReadValue<TValue>() where TValue : struct => default;
        public bool IsPressed() => false; public bool WasPressedThisFrame() => false; public bool WasReleasedThisFrame() => false; public bool WasPerformedThisFrame() => false;
        public bool triggered => false; public bool enabled => true; public InputActionPhase phase => default;
        public InputControl activeControl => null;
        public InputBinding[] bindings => null; public InputActionMap actionMap => null;
        public void Enable() { } public void Disable() { }
        public event Action<CallbackContext> started; public event Action<CallbackContext> performed; public event Action<CallbackContext> canceled;
        public struct CallbackContext { public TValue ReadValue<TValue>() where TValue : struct => default; public bool performed => false; public bool canceled => false; public bool started => false; public InputAction action => null; }
    }
    public class InputActionAsset : UnityEngine.ScriptableObject
    {
        public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false) => null;
        public InputActionMap FindActionMap(string nameOrId, bool throwIfNotFound = false) => null;
        public void Enable() { } public void Disable() { }
    }
    public sealed class InputActionMap { public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false) => null; public void Enable() { } public void Disable() { } }
    public class InputActionReference : UnityEngine.ScriptableObject { public InputAction action => null; }
    public static class InputSystem { public static InputActionAsset actions { get; set; } public static event System.Action<InputDevice, InputDeviceChange> onDeviceChange; public static System.Collections.Generic.IReadOnlyList<InputDevice> devices => null; }
    public enum InputDeviceChange { Added, Removed, Disconnected, Reconnected, Enabled, Disabled, UsageChanged, ConfigurationChanged }
    public class Touchscreen : InputDevice { public static Touchscreen current => null; }
    public class PlayerInput : UnityEngine.Behaviour { public InputActionAsset actions { get; set; } public string currentControlScheme => ""; public void SwitchCurrentActionMap(string mapNameOrId) { } }
    public class InputControl { public InputDevice device => null; public string name => ""; }
    public class InputDevice : InputControl { public bool wasUpdatedThisFrame => false; public double lastUpdateTime => 0; }
    public class ButtonControl : InputControl { public bool isPressed => false; public bool wasPressedThisFrame => false; public bool wasReleasedThisFrame => false; }
    public enum Key { None, Space, Enter, Tab, Escape, LeftShift, A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, F1, F2, F3, F4, F5 }
    public class KeyControl : ButtonControl { public Key keyCode => Key.None; }
    public class Keyboard : InputDevice { public static Keyboard current => null; public KeyControl this[Key key] => null; public ButtonControl anyKey => null; public KeyControl escapeKey => null; public KeyControl spaceKey => null; public KeyControl enterKey => null; public KeyControl tabKey => null; public KeyControl leftShiftKey => null; public KeyControl rightShiftKey => null; public KeyControl leftCtrlKey => null; public KeyControl leftAltKey => null; public KeyControl backquoteKey => null; public KeyControl upArrowKey => null; public KeyControl downArrowKey => null; public KeyControl leftArrowKey => null; public KeyControl rightArrowKey => null; public KeyControl aKey => null; public KeyControl bKey => null; public KeyControl cKey => null; public KeyControl dKey => null; public KeyControl eKey => null; public KeyControl fKey => null; public KeyControl gKey => null; public KeyControl hKey => null; public KeyControl iKey => null; public KeyControl jKey => null; public KeyControl kKey => null; public KeyControl lKey => null; public KeyControl mKey => null; public KeyControl nKey => null; public KeyControl oKey => null; public KeyControl pKey => null; public KeyControl qKey => null; public KeyControl rKey => null; public KeyControl sKey => null; public KeyControl tKey => null; public KeyControl uKey => null; public KeyControl vKey => null; public KeyControl wKey => null; public KeyControl xKey => null; public KeyControl yKey => null; public KeyControl zKey => null; public KeyControl digit0Key => null; public KeyControl digit1Key => null; public KeyControl digit2Key => null; public KeyControl digit3Key => null; public KeyControl digit4Key => null; public KeyControl digit5Key => null; public KeyControl digit6Key => null; public KeyControl digit7Key => null; public KeyControl digit8Key => null; public KeyControl digit9Key => null; public KeyControl f1Key => null; public KeyControl f2Key => null; public KeyControl f3Key => null; public KeyControl f4Key => null; public KeyControl f5Key => null; public KeyControl f6Key => null; public KeyControl f7Key => null; public KeyControl f8Key => null; public KeyControl f9Key => null; public KeyControl f10Key => null; public KeyControl f11Key => null; public KeyControl f12Key => null; }
    public class Pointer : InputDevice { }
    public class Vector2Control : InputControl { public UnityEngine.Vector2 ReadValue() => default; }
    public class Mouse : Pointer { public static Mouse current => null; public ButtonControl leftButton => null; public ButtonControl rightButton => null; public ButtonControl middleButton => null; public Vector2Control position => null; public Vector2Control delta => null; public Vector2Control scroll => null; }
    public class StickControl : Vector2Control { }
    public class Gamepad : InputDevice { public static Gamepad current => null; public ButtonControl startButton => null; public ButtonControl selectButton => null; public ButtonControl buttonSouth => null; public ButtonControl buttonNorth => null; public ButtonControl buttonEast => null; public ButtonControl buttonWest => null; public ButtonControl leftShoulder => null; public ButtonControl rightShoulder => null; public ButtonControl leftTrigger => null; public ButtonControl rightTrigger => null; public StickControl leftStick => null; public StickControl rightStick => null; public void SetMotorSpeeds(float low, float high) { } }
}

namespace UnityEngine.InputSystem
{
    public partial struct InputBinding { [System.Flags] public enum DisplayStringOptions { None = 0, DontUseShortDisplayNames = 1, DontOmitDevice = 2, DontIncludeInteractions = 4, IgnoreBindingOverrides = 8 } public string path { get; set; } public string effectivePath => ""; public string name { get; set; } public bool isComposite => false; public bool isPartOfComposite => false; public string groups { get; set; } public static InputBinding MaskByGroup(string group) => default; }
    public static class InputActionRebindingExtensions
    {
        public static RebindingOperation PerformInteractiveRebinding(this InputAction action, int bindingIndex = -1) => null;
        public static string GetBindingDisplayString(this InputAction action, int bindingIndex, InputBinding.DisplayStringOptions options = default) => "";
        public static string GetBindingDisplayString(this InputAction action, InputBinding.DisplayStringOptions options = default) => "";
        public static string GetBindingDisplayString(this InputAction action, InputBinding bindingMask, InputBinding.DisplayStringOptions options = default) => "";
        public static void RemoveAllBindingOverrides(this InputActionAsset asset) { }
        public static void RemoveBindingOverride(this InputAction action, int bindingIndex) { }
        public static string SaveBindingOverridesAsJson(this InputActionAsset asset) => "";
        public static void LoadBindingOverridesFromJson(this InputActionAsset asset, string json, bool removeExisting = true) { }
        public sealed class RebindingOperation : System.IDisposable
        {
            public RebindingOperation WithControlsExcluding(string path) => this; public RebindingOperation WithCancelingThrough(string path) => this;
            public RebindingOperation OnMatchWaitForAnother(float seconds) => this; public RebindingOperation WithExpectedControlType(string type) => this;
            public RebindingOperation OnComplete(System.Action<RebindingOperation> callback) => this; public RebindingOperation OnCancel(System.Action<RebindingOperation> callback) => this;
            public RebindingOperation Start() => this; public void Cancel() { } public void Dispose() { } public InputAction action => null;
        }
    }
}

namespace UnityEngine.Animations.Rigging
{
    public class Rig : UnityEngine.Behaviour { public float weight { get; set; } }
    public class RigBuilder : UnityEngine.Behaviour { public void Build() { } }
    public interface IRigConstraint { float weight { get; set; } }
    public class TwoBoneIKConstraint : UnityEngine.Behaviour, IRigConstraint { public float weight { get; set; } }
    public class MultiAimConstraint : UnityEngine.Behaviour, IRigConstraint { public float weight { get; set; } }
}

namespace Unity.Cinemachine
{
    public class CinemachineCamera : UnityEngine.Behaviour { public int Priority { get; set; } public UnityEngine.Transform Follow { get; set; } public UnityEngine.Transform LookAt { get; set; } }
    public class CinemachineImpulseSource : UnityEngine.Behaviour { public void GenerateImpulse() { } public void GenerateImpulse(float force) { } public void GenerateImpulse(UnityEngine.Vector3 velocity) { }
        public void GenerateImpulseWithForce(float force) { } public void GenerateImpulseWithVelocity(UnityEngine.Vector3 velocity) { } public void GenerateImpulseAt(UnityEngine.Vector3 position, UnityEngine.Vector3 velocity) { } }
    public class CinemachineImpulseListener : UnityEngine.Behaviour { }
    public class CinemachineFollow : UnityEngine.Behaviour { public UnityEngine.Vector3 FollowOffset { get; set; } }
    public class CinemachineOrbitalFollow : UnityEngine.Behaviour { public float Radius { get; set; } }
    public class CinemachineRotationComposer : UnityEngine.Behaviour { }
    public class CinemachineInputAxisController : UnityEngine.Behaviour { }
    public class CinemachineBrain : UnityEngine.Behaviour { public bool IsBlending => false; public UnityEngine.Object ActiveVirtualCamera => null; }
}

namespace UnityEngine.Rendering
{
    public enum IndexFormat { UInt16, UInt32 }
}
namespace UnityEngine.Rendering
{
    public enum ShadowCastingMode { Off, On, TwoSided, ShadowsOnly }
    public abstract class VolumeParameter { public bool overrideState { get; set; } }
    public class VolumeParameter<T> : VolumeParameter { public T value { get; set; } public void Override(T x) { } }
    public class FloatParameter : VolumeParameter<float> { public FloatParameter(float v) { } }
    public class ClampedFloatParameter : VolumeParameter<float> { public ClampedFloatParameter(float v, float min, float max) { } }
    public class MinFloatParameter : VolumeParameter<float> { public MinFloatParameter(float v, float min) { } }
    public class ColorParameter : VolumeParameter<UnityEngine.Color> { public ColorParameter(UnityEngine.Color v) { } }
    public class BoolParameter : VolumeParameter<bool> { public BoolParameter(bool v) { } }
    public class VolumeComponent : UnityEngine.ScriptableObject { public bool active { get; set; } }
    public class VolumeProfile : UnityEngine.ScriptableObject { public bool TryGet<T>(out T component) where T : VolumeComponent { component = null; return false; } public T Add<T>(bool overrides = false) where T : VolumeComponent => null; public bool Has<T>() where T : VolumeComponent => false; }
    public class Volume : UnityEngine.Behaviour { public float weight { get; set; } public float priority { get; set; } public bool isGlobal { get; set; } public VolumeProfile profile { get; set; } public VolumeProfile sharedProfile { get; set; } public float blendDistance { get; set; } }
}

namespace UnityEngine.Pool
{
    public class ObjectPool<T> : System.IDisposable where T : class
    {
        public ObjectPool(System.Func<T> createFunc, System.Action<T> actionOnGet = null, System.Action<T> actionOnRelease = null, System.Action<T> actionOnDestroy = null, bool collectionCheck = true, int defaultCapacity = 10, int maxSize = 10000) { }
        public int CountAll => 0; public int CountActive => 0; public int CountInactive => 0;
        public T Get() => null; public void Release(T element) { } public void Clear() { } public void Dispose() { }
    }
    public static class ListPool<T> { public static System.Collections.Generic.List<T> Get() => null; public static void Release(System.Collections.Generic.List<T> l) { } }
}

namespace UnityEngine
{
    public static class GUI { public static void Label(Rect r, string text) { } public static bool Button(Rect r, string text) => false; public static Color color { get; set; } public static Matrix4x4 matrix { get; set; } public static void DrawTexture(Rect r, Texture t) { } public static void Box(Rect r, GUIContent c) { } }
    public static class GUIUtility { public static void RotateAroundPivot(float angle, Vector2 pivot) { } public static void ScaleAroundPivot(Vector2 scale, Vector2 pivot) { } }
    public class GUIContent { public GUIContent() { } public GUIContent(string text) { } public GUIContent(string text, string tooltip) { } public string text { get; set; } public string tooltip { get; set; } public static GUIContent none => null; }
    public sealed class GUILayoutOption { }
    public class GUIStyle { }
    public abstract class PropertyAttribute : Attribute { }
    public static class GUILayout { public static void Label(string text, params GUILayoutOption[] o) { } public static bool Button(string text, params GUILayoutOption[] o) => false; public static void FlexibleSpace() { } public static void Space(float px) { } public static GUILayoutOption Width(float w) => null; public static GUILayoutOption Height(float h) => null; public static GUILayoutOption ExpandWidth(bool e) => null; public static void BeginHorizontal(params GUILayoutOption[] o) { } public static void EndHorizontal() { } public static bool Toggle(bool v, string label, params GUILayoutOption[] o) => v; }
}

namespace UnityEngine.Rendering.Universal
{
    public class DecalProjector : UnityEngine.Behaviour { public UnityEngine.Vector3 size { get; set; } public UnityEngine.Vector3 pivot { get; set; } public UnityEngine.Material material { get; set; } public float fadeFactor { get; set; } }
    public class Vignette : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.ClampedFloatParameter intensity; public UnityEngine.Rendering.ColorParameter color; public UnityEngine.Rendering.ClampedFloatParameter smoothness; }
    public class ColorAdjustments : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.FloatParameter postExposure; public UnityEngine.Rendering.ClampedFloatParameter contrast; public UnityEngine.Rendering.ClampedFloatParameter saturation; public UnityEngine.Rendering.ColorParameter colorFilter; public UnityEngine.Rendering.ClampedFloatParameter hueShift; }
    public class Bloom : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.MinFloatParameter intensity; public UnityEngine.Rendering.MinFloatParameter threshold; public UnityEngine.Rendering.ColorParameter tint; }
    public class ChromaticAberration : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.ClampedFloatParameter intensity; }
    public class FilmGrain : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.ClampedFloatParameter intensity; }
    public class DepthOfField : UnityEngine.Rendering.VolumeComponent { public UnityEngine.Rendering.MinFloatParameter focusDistance; }
}

namespace UnityEngine.UIElements
{
    using System;
    using System.Collections.Generic;
    public enum DisplayStyle { Flex, None }
    public enum LengthUnit { Pixel, Percent }
    public struct Length { public Length(float value, LengthUnit unit) { } public static Length Percent(float value) => default; }
    public struct StyleLength { public static implicit operator StyleLength(float v) => default; public static implicit operator StyleLength(Length v) => default; }
    public struct StyleEnum<T> where T : struct { public static implicit operator StyleEnum<T>(T v) => default; }
    public struct StyleFloat { public static implicit operator StyleFloat(float v) => default; }
    public struct StyleColor { public static implicit operator StyleColor(Color v) => default; }
    public class IStyle { public StyleEnum<DisplayStyle> display { get; set; } public StyleLength width { get; set; } public StyleLength height { get; set; } public StyleFloat opacity { get; set; } public StyleColor backgroundColor { get; set; } public StyleColor color { get; set; } public StyleLength left { get; set; } public StyleLength top { get; set; } }
    public class EventBase { public void StopPropagation() { } }
    public class EventBase<T> : EventBase where T : EventBase<T>, new() { }
    public class ChangeEvent<T> : EventBase<ChangeEvent<T>> { public T newValue => default; public T previousValue => default; }
    public class ClickEvent : EventBase<ClickEvent> { }
    public class NavigationCancelEvent : EventBase<NavigationCancelEvent> { }
    public class PointerEnterEvent : EventBase<PointerEnterEvent> { }
    public class FocusInEvent : EventBase<FocusInEvent> { }
    public delegate void EventCallback<in TEventType>(TEventType evt);
    public class VisualElement
    {
        public IStyle style => null; public string name { get; set; } public bool enabledSelf => true; public void SetEnabled(bool value) { }
        public T Q<T>(string name = null, string className = null) where T : VisualElement => null;
        public VisualElement Q(string name = null, string className = null) => null;
        public void AddToClassList(string c) { } public void RemoveFromClassList(string c) { } public void EnableInClassList(string c, bool enable) { } public bool ClassListContains(string c) => false;
        public void RegisterCallback<TEventType>(EventCallback<TEventType> callback) where TEventType : EventBase<TEventType>, new() { }
        public void UnregisterCallback<TEventType>(EventCallback<TEventType> callback) where TEventType : EventBase<TEventType>, new() { }
        public void Add(VisualElement child) { } public void Clear() { } public void Focus() { } public bool focusable { get; set; } public void Blur() { }
        public object userData { get; set; } public bool visible { get; set; }
    }
    public class TextElement : VisualElement { public string text { get; set; } }
    public class Label : TextElement { public Label() { } public Label(string text) { } }
    public class Button : TextElement { public event Action clicked; public Button() { } public Button(Action clickEvent) { } void Touch() { clicked?.Invoke(); } }
    public class BaseField<T> : VisualElement { public T value { get; set; } public void SetValueWithoutNotify(T v) { } public string label { get; set; } }
    public static class INotifyValueChangedExtensions { public static bool RegisterValueChangedCallback<T>(this BaseField<T> control, EventCallback<ChangeEvent<T>> callback) => true; public static bool UnregisterValueChangedCallback<T>(this BaseField<T> control, EventCallback<ChangeEvent<T>> callback) => true; }
    public class Slider : BaseField<float> { public float lowValue { get; set; } public float highValue { get; set; } }
    public class SliderInt : BaseField<int> { }
    public class Toggle : BaseField<bool> { }
    public class DropdownField : BaseField<string> { public List<string> choices { get; set; } public int index { get; set; } }
    public class ProgressBar : VisualElement { public float value { get; set; } public float lowValue { get; set; } public float highValue { get; set; } public string title { get; set; } }
    public class VisualTreeAsset : Object { public TemplateContainer Instantiate() => null; public void CloneTree(VisualElement target) { } }
    public class TemplateContainer : VisualElement { }
    public class UIDocument : Behaviour { public VisualElement rootVisualElement => null; public VisualTreeAsset visualTreeAsset { get; set; } }
}

namespace UnityEngine.VFX
{
    public class VisualEffect : UnityEngine.Behaviour
    {
        public void Play() { } public void Stop() { } public void Reinit() { } public void SendEvent(string name) { } public void SendEvent(int id) { }
        public void SetFloat(string name, float v) { } public void SetInt(string name, int v) { } public void SetBool(string name, bool v) { } public void SetVector3(string name, UnityEngine.Vector3 v) { } public void SetVector4(string name, UnityEngine.Vector4 v) { }
        public void SetFloat(int id, float v) { } public void SetVector3(int id, UnityEngine.Vector3 v) { }
        public bool HasFloat(string name) => false; public bool HasVector3(string name) => false; public float GetFloat(string name) => 0;
        public int aliveParticleCount => 0; public float playRate { get; set; } public bool pause { get; set; }
    }
}

namespace UnityEngine.Playables
{
    public enum PlayState { Paused, Playing }
    public enum DirectorWrapMode { Hold, Loop, None }
    public class PlayableAsset : UnityEngine.ScriptableObject { public virtual double duration => 0; }
    public struct Playable { public static Playable Null => default; }
    public struct PropertyName { public PropertyName(string name) { } public static implicit operator PropertyName(string name) => default; }
    public interface INotification { PropertyName id { get; } }
    public interface INotificationReceiver { void OnNotify(Playable origin, INotification notification, object context); }
    public class PlayableDirector : UnityEngine.Behaviour
    {
        public void Play() { } public void Play(PlayableAsset asset) { } public void Stop() { } public void Pause() { } public void Resume() { } public void Evaluate() { } public void RebuildGraph() { }
        public double time { get; set; } public double duration => 0; public double initialTime { get; set; } public PlayState state => default;
        public DirectorWrapMode extrapolationMode { get; set; } public PlayableAsset playableAsset { get; set; } public bool playOnAwake { get; set; }
        public event System.Action<PlayableDirector> played; public event System.Action<PlayableDirector> stopped; public event System.Action<PlayableDirector> paused;
        public void SetGenericBinding(UnityEngine.Object key, UnityEngine.Object value) { }
    }
}
namespace UnityEngine.Timeline
{
    public class Marker : UnityEngine.ScriptableObject { public double time { get; set; } }
    public class SignalAsset : UnityEngine.ScriptableObject { }
    public class TimelineAsset : UnityEngine.Playables.PlayableAsset { }
}

namespace UnityEngine.Tilemaps
{
    public class TileBase : UnityEngine.ScriptableObject { }
    public class Tile : TileBase { public UnityEngine.Sprite sprite { get; set; } public UnityEngine.Color color { get; set; } }
    public class GridLayout : UnityEngine.Behaviour { public UnityEngine.Vector3 cellSize => default; public UnityEngine.Vector3Int WorldToCell(UnityEngine.Vector3 worldPosition) => default; public UnityEngine.Vector3 CellToWorld(UnityEngine.Vector3Int cellPosition) => default; }
    public class Grid : GridLayout { public UnityEngine.Vector3 GetCellCenterWorld(UnityEngine.Vector3Int position) => default; }
    public class Tilemap : GridLayout
    {
        public TileBase GetTile(UnityEngine.Vector3Int position) => null; public T GetTile<T>(UnityEngine.Vector3Int position) where T : TileBase => null;
        public void SetTile(UnityEngine.Vector3Int position, TileBase tile) { } public bool HasTile(UnityEngine.Vector3Int position) => false;
        public UnityEngine.Vector3 GetCellCenterWorld(UnityEngine.Vector3Int position) => default; public void RefreshTile(UnityEngine.Vector3Int position) { } public void CompressBounds() { }
        public UnityEngine.Color color { get; set; }
    }
    public class TilemapCollider2D : UnityEngine.Collider2D { }
}

namespace UnityEngine.InputSystem.OnScreen
{
    public abstract class OnScreenControl : UnityEngine.MonoBehaviour
    {
        protected abstract string controlPathInternal { get; set; }
        public string controlPath { get => controlPathInternal; set => controlPathInternal = value; }
        protected void SendValueToControl<TValue>(TValue value) where TValue : struct { }
        protected void SentDefaultValueToControl() { }
        protected virtual void OnEnable() { } protected virtual void OnDisable() { }
    }
    public class OnScreenStick : OnScreenControl { protected override string controlPathInternal { get; set; } public float movementRange { get; set; } }
    public class OnScreenButton : OnScreenControl { protected override string controlPathInternal { get; set; } }
}
namespace UnityEngine.InputSystem.EnhancedTouch
{
    public static class EnhancedTouchSupport { public static void Enable() { } public static void Disable() { } public static bool enabled => false; }
    public class Finger { public int index => 0; }
    public enum TouchPhase { None, Began, Moved, Ended, Canceled, Stationary }
    public struct Touch
    {
        public static System.Collections.Generic.IReadOnlyList<Touch> activeTouches => null;
        public UnityEngine.Vector2 screenPosition => default; public UnityEngine.Vector2 startScreenPosition => default; public UnityEngine.Vector2 delta => default;
        public TouchPhase phase => default; public Finger finger => null; public int touchId => 0; public bool isInProgress => false; public double startTime => 0;
    }
}

namespace Unity.Profiling
{
    public enum ProfilerCategory { Render, Scripts, Memory, Physics, Animation, Ai, Audio, Gui, Internal }
    public struct ProfilerMarker
    {
        public ProfilerMarker(string name) { }
        public ProfilerMarker(ProfilerCategory category, string name) { }
        public void Begin() { } public void End() { }
        public AutoScope Auto() => default;
        public struct AutoScope : System.IDisposable { public void Dispose() { } }
    }
    public struct ProfilerRecorder : System.IDisposable
    {
        public static ProfilerRecorder StartNew(ProfilerCategory category, string statName, int capacity = 1) => default;
        public long LastValue => 0; public bool Valid => false; public long CurrentValue => 0; public void Dispose() { }
    }
}
namespace UnityEngine.Profiling
{
    public static class Profiler { public static void BeginSample(string name) { } public static void EndSample() { } public static long GetTotalAllocatedMemoryLong() => 0; public static long GetMonoUsedSizeLong() => 0; }
}

namespace UnityEditor
{
    public enum BuildTarget { StandaloneWindows64, StandaloneOSX, StandaloneLinux64, Android, iOS, WebGL }
    public enum BuildTargetGroup { Standalone, Android, iOS, WebGL }
    [System.Flags] public enum BuildOptions { None = 0, Development = 1, AutoRunPlayer = 4, ConnectWithProfiler = 256, AllowDebugging = 512, CompressWithLz4 = 1024, CompressWithLz4HC = 2048, CleanBuildCache = 4096 }
    public struct BuildPlayerOptions { public string[] scenes { get; set; } public string locationPathName { get; set; } public BuildTarget target { get; set; } public BuildTargetGroup targetGroup { get; set; } public BuildOptions options { get; set; } }
    public class EditorBuildSettingsScene { public bool enabled { get; set; } public string path { get; set; } }
    public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes { get; set; } }
    public static class EditorUserBuildSettings { public static bool buildAppBundle { get; set; } public static BuildTarget activeBuildTarget => default; public static bool development { get; set; } }
    public static class PlayerSettings
    {
        public static string bundleVersion { get; set; } public static string productName { get; set; } public static string companyName { get; set; }
        public static class Android { public static int bundleVersionCode { get; set; } public static bool useCustomKeystore { get; set; } }
    }
    public static class BuildPipeline { public static Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions options) => null; }
    public sealed class MenuItem : System.Attribute { public MenuItem(string itemName) { } public MenuItem(string itemName, bool isValidateFunction, int priority) { } }
    public static class EditorUtility { public static void RevealInFinder(string path) { } public static bool DisplayDialog(string title, string message, string ok, string cancel = "") => true; public static void SetDirty(UnityEngine.Object o) { } public static void DisplayProgressBar(string title, string info, float progress) { } public static void ClearProgressBar() { } }
    public static class AssetDatabase { public static void SaveAssets() { } public static void Refresh() { } }
    public static class EditorApplication { public static bool isPlaying { get; set; } public static bool isPaused { get; set; } public static void ExitPlaymode() { } public static void EnterPlaymode() { } }
}
namespace UnityEditor.Build.Reporting
{
    public enum BuildResult { Unknown, Succeeded, Failed, Cancelled }
    public class BuildSummary { public BuildResult result => default; public ulong totalSize => 0; public System.TimeSpan totalTime => default; public int totalErrors => 0; public string outputPath => ""; }
    public class BuildReport { public BuildSummary summary => null; }
}
namespace UnityEditor.Build
{
    public interface IPreprocessBuildWithReport { int callbackOrder { get; } void OnPreprocessBuild(UnityEditor.Build.Reporting.BuildReport report); }
}

namespace Unity.Netcode
{
    public enum SendTo { Server, Owner, NotOwner, Everyone, ClientsAndHost, NotServer, Me, NotMe, Authority, NotAuthority }
    public enum NetworkVariableReadPermission { Everyone, Owner }
    public enum NetworkVariableWritePermission { Server, Owner }
    public struct RpcReceiveParams { public ulong SenderClientId; }
    public struct RpcParams { public RpcReceiveParams Receive; }
    [System.AttributeUsage(System.AttributeTargets.Method)] public class RpcAttribute : System.Attribute { public RpcAttribute(SendTo target) { } public bool RequireOwnership { get; set; } }
    public class NetworkVariable<T>
    {
        public NetworkVariable(T value = default, NetworkVariableReadPermission readPerm = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePerm = NetworkVariableWritePermission.Server) { }
        public T Value { get; set; }
        public delegate void OnValueChangedDelegate(T previousValue, T newValue);
        public OnValueChangedDelegate OnValueChanged;
    }
    public class NetworkObject : UnityEngine.MonoBehaviour
    {
        public ulong NetworkObjectId => 0; public ulong OwnerClientId => 0; public bool IsSpawned => false; public bool IsOwner => false; public bool IsPlayerObject => false;
        public void Spawn(bool destroyWithScene = false) { } public void SpawnWithOwnership(ulong clientId, bool destroyWithScene = false) { } public void Despawn(bool destroy = true) { } public void ChangeOwnership(ulong clientId) { }
    }
    public abstract class NetworkBehaviour : UnityEngine.MonoBehaviour
    {
        public bool IsOwner => false; public bool IsServer => false; public bool IsClient => false; public bool IsHost => false; public bool IsLocalPlayer => false; public bool IsSpawned => false;
        public ulong OwnerClientId => 0; public NetworkObject NetworkObject => null; public NetworkManager NetworkManager => null;
        public virtual void OnNetworkSpawn() { } public virtual void OnNetworkDespawn() { }
    }
    public class NetworkClient { public ulong ClientId => 0; public NetworkObject PlayerObject => null; }
    public class NetworkManager : UnityEngine.MonoBehaviour
    {
        public static NetworkManager Singleton => null;
        public bool StartHost() => false; public bool StartClient() => false; public bool StartServer() => false; public void Shutdown(bool discardMessageQueue = false) { }
        public bool IsServer => false; public bool IsClient => false; public bool IsHost => false; public bool IsListening => false; public ulong LocalClientId => 0;
        public System.Collections.Generic.IReadOnlyList<ulong> ConnectedClientsIds => null;
        public System.Collections.Generic.IReadOnlyDictionary<ulong, NetworkClient> ConnectedClients => null;
        public event System.Action<ulong> OnClientConnectedCallback; public event System.Action<ulong> OnClientDisconnectCallback;
        public NetworkTime ServerTime => default;
    }
    public struct NetworkTime { public double Time => 0; public float TimeAsFloat => 0; }
}
namespace Unity.Netcode.Components
{
    public class NetworkTransform : Unity.Netcode.NetworkBehaviour { }
    public class NetworkAnimator : Unity.Netcode.NetworkBehaviour { }
}
namespace Unity.Netcode.Transports.UTP
{
    public class UnityTransport : UnityEngine.MonoBehaviour { public void SetConnectionData(string ipv4Address, ushort port, string listenAddress = null) { } }
}

namespace Unity.Collections
{
    public struct FixedString32Bytes { public FixedString32Bytes(string s) { } public override string ToString() => ""; public static implicit operator FixedString32Bytes(string s) => default; }
}

namespace UnityEngine.ResourceManagement.AsyncOperations
{
    public enum AsyncOperationStatus { None, Succeeded, Failed }
    public struct AsyncOperationHandle<T>
    {
        public T Result => default; public AsyncOperationStatus Status => default; public bool IsDone => true; public float PercentComplete => 1;
        public System.Threading.Tasks.Task<T> Task => null; public System.Exception OperationException => null; public bool IsValid() => true;
        public event System.Action<AsyncOperationHandle<T>> Completed;
    }
    public struct AsyncOperationHandle
    {
        public object Result => null; public AsyncOperationStatus Status => default; public bool IsDone => true; public float PercentComplete => 1;
        public System.Threading.Tasks.Task<object> Task => null; public bool IsValid() => true;
    }
}
namespace UnityEngine.ResourceManagement.ResourceProviders
{
    public struct SceneInstance { public UnityEngine.SceneManagement.Scene Scene => default; }
}
namespace UnityEngine.AddressableAssets
{
    using UnityEngine.ResourceManagement.AsyncOperations;
    public static class Addressables
    {
        public enum MergeMode { None, UseFirst, Union, Intersection }
        public static AsyncOperationHandle<T> LoadAssetAsync<T>(object key) => default;
        public static AsyncOperationHandle<System.Collections.Generic.IList<T>> LoadAssetsAsync<T>(object key, System.Action<T> callback) => default;
        public static AsyncOperationHandle<GameObject> InstantiateAsync(object key, Vector3 position, Quaternion rotation, Transform parent = null) => default;
        public static AsyncOperationHandle<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance> LoadSceneAsync(object key, UnityEngine.SceneManagement.LoadSceneMode loadMode = UnityEngine.SceneManagement.LoadSceneMode.Single) => default;
        public static void Release<T>(AsyncOperationHandle<T> handle) { } public static void Release<T>(T obj) { } public static bool ReleaseInstance(GameObject instance) => true;
        public static AsyncOperationHandle<long> GetDownloadSizeAsync(object key) => default;
        public static AsyncOperationHandle DownloadDependenciesAsync(object key, bool autoReleaseHandle = false) => default;
    }
    [System.Serializable] public class AssetReference
    {
        public object RuntimeKey => null; public bool RuntimeKeyIsValid() => true; public Object Asset => null;
        public AsyncOperationHandle<T> LoadAssetAsync<T>() => default; public AsyncOperationHandle<GameObject> InstantiateAsync(Vector3 position, Quaternion rotation, Transform parent = null) => default;
        public void ReleaseAsset() { } public void ReleaseInstance(GameObject obj) { }
    }
    [System.Serializable] public class AssetReferenceT<TObject> : AssetReference where TObject : Object { public AsyncOperationHandle<TObject> LoadAssetAsync() => default; }
    [System.Serializable] public class AssetReferenceGameObject : AssetReferenceT<GameObject> { }
    [System.Serializable] public class AssetLabelReference { public string labelString { get; set; } public object RuntimeKey => null; }
}
namespace UnityEngine.Localization
{
    public struct LocaleIdentifier { public string Code => ""; public System.Globalization.CultureInfo CultureInfo => null; }
    public class Locale : ScriptableObject { public LocaleIdentifier Identifier => default; public string LocaleName => ""; }
    [System.Serializable] public class LocalizedString
    {
        public LocalizedString() { } public LocalizedString(string tableReference, string entryReference) { }
        public System.Collections.Generic.IList<object> Arguments { get; set; }
        public string GetLocalizedString() => ""; public string GetLocalizedString(params object[] arguments) => "";
        public void RefreshString() { } public bool IsEmpty => false;
        public delegate void ChangeHandler(string value);
        public event ChangeHandler StringChanged;
    }
}
namespace UnityEngine.Localization.Settings
{
    using UnityEngine.ResourceManagement.AsyncOperations;
    public class AvailableLocales { public System.Collections.Generic.List<UnityEngine.Localization.Locale> Locales => null; public UnityEngine.Localization.Locale GetLocale(string code) => null; }
    public class LocalizedStringDatabase { public string GetLocalizedString(string table, string entry) => ""; }
    public static class LocalizationSettings
    {
        public static UnityEngine.Localization.Locale SelectedLocale { get; set; }
        public static AvailableLocales AvailableLocales => null;
        public static AsyncOperationHandle InitializationOperation => default;
        public static LocalizedStringDatabase StringDatabase => null;
        public static event System.Action<UnityEngine.Localization.Locale> SelectedLocaleChanged;
    }
}

namespace UnityEditor
{
    using UnityEngine;
    [System.AttributeUsage(System.AttributeTargets.Class)] public sealed class CustomEditor : System.Attribute { public CustomEditor(System.Type inspectedType) { } public CustomEditor(System.Type inspectedType, bool editorForChildClasses) { } }
    [System.AttributeUsage(System.AttributeTargets.Class)] public sealed class CanEditMultipleObjects : System.Attribute { }
    [System.AttributeUsage(System.AttributeTargets.Class, AllowMultiple = true)] public sealed class CustomPropertyDrawer : System.Attribute { public CustomPropertyDrawer(System.Type type) { } public CustomPropertyDrawer(System.Type type, bool useForChildren) { } }
    public enum MessageType { None, Info, Warning, Error }
    public enum SerializedPropertyType { Generic, Integer, Boolean, Float, String, Color, ObjectReference, Vector3 }
    public class SerializedProperty
    {
        public float floatValue { get; set; } public int intValue { get; set; } public bool boolValue { get; set; } public string stringValue { get; set; } public Object objectReferenceValue { get; set; }
        public Vector3 vector3Value { get; set; } public Vector2 vector2Value { get; set; } public Color colorValue { get; set; } public int arraySize { get; set; } public bool isExpanded { get; set; }
        public string propertyPath => ""; public string displayName => ""; public string name => ""; public SerializedPropertyType propertyType => default; public SerializedObject serializedObject => null;
        public SerializedProperty GetArrayElementAtIndex(int i) => null; public void InsertArrayElementAtIndex(int i) { } public void DeleteArrayElementAtIndex(int i) { } public SerializedProperty FindPropertyRelative(string name) => null;
    }
    public class SerializedObject
    {
        public SerializedObject(Object obj) { } public Object targetObject => null;
        public void Update() { } public bool ApplyModifiedProperties() => true; public SerializedProperty FindProperty(string path) => null;
    }
    public class Editor : ScriptableObject
    {
        public Object target { get; set; } public Object[] targets => null; public SerializedObject serializedObject => null;
        public virtual void OnInspectorGUI() { } public bool DrawDefaultInspector() => true; public void Repaint() { }
    }
    public abstract class PropertyDrawer
    {
        public PropertyAttribute attribute => null;
        public virtual void OnGUI(Rect position, SerializedProperty property, GUIContent label) { }
        public virtual float GetPropertyHeight(SerializedProperty property, GUIContent label) => 18f;
    }
    public class EditorWindow : ScriptableObject
    {
        public static T GetWindow<T>(string title) where T : EditorWindow => null; public static T GetWindow<T>() where T : EditorWindow => null;
        public GUIContent titleContent { get; set; } public Vector2 minSize { get; set; } public void Show() { } public void Repaint() { } public void Close() { }
    }
    public static class EditorGUILayout
    {
        public static bool PropertyField(SerializedProperty p, params GUILayoutOption[] o) => true; public static bool PropertyField(SerializedProperty p, GUIContent label, params GUILayoutOption[] o) => true; public static bool PropertyField(SerializedProperty p, bool includeChildren, params GUILayoutOption[] o) => true;
        public static void LabelField(string label, params GUILayoutOption[] o) { } public static void LabelField(string label, string label2, params GUILayoutOption[] o) { } public static void LabelField(string label, GUIStyle style, params GUILayoutOption[] o) { }
        public static void Space() { } public static void Space(float px) { } public static void HelpBox(string message, MessageType type) { }
        public static void BeginHorizontal(params GUILayoutOption[] o) { } public static void EndHorizontal() { } public static void BeginVertical(params GUILayoutOption[] o) { } public static void EndVertical() { }
        public static Vector2 BeginScrollView(Vector2 scroll, params GUILayoutOption[] o) => scroll; public static void EndScrollView() { }
        public static bool Foldout(bool open, string label, bool toggleOnLabelClick = false) => open; public static bool Toggle(string label, bool v, params GUILayoutOption[] o) => v;
        public static float FloatField(string label, float v, params GUILayoutOption[] o) => v; public static int IntField(string label, int v, params GUILayoutOption[] o) => v; public static float Slider(string label, float v, float min, float max, params GUILayoutOption[] o) => v;
        public static Object ObjectField(string label, Object obj, System.Type type, bool allowSceneObjects, params GUILayoutOption[] o) => obj;
        public static string TextField(string label, string v, params GUILayoutOption[] o) => v;
    }
    public static class EditorGUI
    {
        public static int indentLevel { get; set; }
        public static GUIContent BeginProperty(Rect r, GUIContent label, SerializedProperty p) => label; public static void EndProperty() { }
        public static Rect PrefixLabel(Rect r, GUIContent label) => r; public static bool PropertyField(Rect r, SerializedProperty p, GUIContent label) => true; public static bool PropertyField(Rect r, SerializedProperty p) => true;
        public static float Slider(Rect r, GUIContent label, float v, float min, float max) => v; public static void LabelField(Rect r, string label) { } public static void LabelField(Rect r, GUIContent label, GUIContent label2) { }
        public static void BeginChangeCheck() { } public static bool EndChangeCheck() => false; public static void DrawRect(Rect r, Color c) { } public static void HelpBox(Rect r, string message, MessageType type) { }
        public static void ProgressBar(Rect r, float value, string text) { } public static void MinMaxSlider(Rect r, ref float minValue, ref float maxValue, float minLimit, float maxLimit) { } public static float FloatField(Rect r, float v) => v;
    }
    public static class EditorGUIUtility { public static float singleLineHeight => 18f; public static float standardVerticalSpacing => 2f; public static float labelWidth { get; set; } }
    public static class EditorStyles { public static GUIStyle boldLabel => null; public static GUIStyle miniLabel => null; public static GUIStyle helpBox => null; }
    public static class Handles
    {
        public static Color color { get; set; }
        public static Vector3 PositionHandle(Vector3 position, Quaternion rotation) => position;
        public static void DrawLine(Vector3 a, Vector3 b) { } public static void DrawLine(Vector3 a, Vector3 b, float thickness) { } public static void DrawDottedLine(Vector3 a, Vector3 b, float screenSpaceSize) { }
        public static void DrawWireDisc(Vector3 center, Vector3 normal, float radius) { } public static void Label(Vector3 position, string text) { }
        public static void BeginGUI() { } public static void EndGUI() { }
    }
    public static class Undo
    {
        public static void RecordObject(Object obj, string name) { } public static void RegisterCreatedObjectUndo(Object obj, string name) { } public static void DestroyObjectImmediate(Object obj) { }
        public static void RegisterCompleteObjectUndo(Object obj, string name) { } public static void SetCurrentGroupName(string name) { } public static int GetCurrentGroup() => 0; public static void CollapseUndoOperations(int group) { }
    }
    public static class Selection { public static GameObject activeGameObject { get; set; } public static Object activeObject { get; set; } public static GameObject[] gameObjects => null; public static System.Action selectionChanged; }
    public class SceneView : EditorWindow { public static void RepaintAll() { } public static System.Action<SceneView> duringSceneGui; }
}

namespace NUnit.Framework
{
    [System.AttributeUsage(System.AttributeTargets.Method)] public class TestAttribute : System.Attribute { }
    [System.AttributeUsage(System.AttributeTargets.Method)] public class SetUpAttribute : System.Attribute { }
    [System.AttributeUsage(System.AttributeTargets.Method)] public class TearDownAttribute : System.Attribute { }
    [System.AttributeUsage(System.AttributeTargets.Method)] public class OneTimeSetUpAttribute : System.Attribute { }
    [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)] public class TestCaseAttribute : System.Attribute { public TestCaseAttribute(params object[] args) { } public object ExpectedResult { get; set; } }
    [System.AttributeUsage(System.AttributeTargets.Class)] public class TestFixtureAttribute : System.Attribute { }
    public static class Assert
    {
        public static void AreEqual(object expected, object actual, string message = null) { }
        public static void AreEqual(float expected, float actual, float delta, string message = null) { }
        public static void AreNotEqual(object expected, object actual, string message = null) { }
        public static void IsTrue(bool condition, string message = null) { } public static void IsFalse(bool condition, string message = null) { }
        public static void IsNull(object o, string message = null) { } public static void IsNotNull(object o, string message = null) { }
        public static void Greater(float a, float b, string message = null) { } public static void Less(float a, float b, string message = null) { }
        public static void AreSame(object expected, object actual, string message = null) { }
        public static T Throws<T>(System.Action code) where T : System.Exception => null;
        public static void Fail(string message = null) { }
    }
}
namespace UnityEngine.TestTools
{
    [System.AttributeUsage(System.AttributeTargets.Method)] public class UnityTestAttribute : System.Attribute { }
    public static class LogAssert { public static void Expect(UnityEngine.LogType type, string message) { } public static void NoUnexpectedReceived() { } public static bool ignoreFailingMessages { get; set; } }
}
