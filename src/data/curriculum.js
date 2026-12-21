// The whole course: five tracks ("movements") of modules.
// Each module: [id, title, level, topics, what students build, lesson slug or null, take after]
// Add a lesson by writing src/pages/lessons/<slug>.mdx and putting <slug> in the sixth field.
// Levels are shown as music dynamics: p (beginner) up to ff (internals).
export const LEVELS = {
  b: ['p', 'Beginner'],
  i: ['mf', 'Intermediate'],
  a: ['f', 'Advanced'],
  x: ['ff', 'Internals'],
};

export const T = [
{id:'f',num:'I',name:'Foundations',tag:'Basics',blurb:'Everything you need to write real programs: the tools, types, control flow, methods, strings, collections and errors. Start here even if you know another language, because C# has its own habits.',mods:[
['f1','Your first C# program','b','What .NET is; installing the .NET SDK; dotnet new, run and build; top-level statements; Visual Studio, VS Code and Rider; what actually runs when you press Run','Hello, World three ways, then look at the IL it turns into','hello'],
['f2','Variables and built-in types','b','int, long, double, decimal, bool, char and string; var; literals and digit separators; const; implicit and explicit conversions; overflow and checked','A unit converter that never loses a cent, thanks to decimal','variables-and-types'],
['f3','Operators and expressions','b','Arithmetic and integer division, %, compound assignment, ++ and --, comparisons, && and || short-circuiting, the ternary operator, ?? and ?., precedence','A bill splitter with tips and rounding','operators-and-expressions'],
['f4','Control flow','b','if and else, switch statements, a first look at switch expressions, while, do, for and foreach, break and continue','A number-guessing game with a play-again loop','control-flow'],
['f5','Methods','b','Parameters and return values, overloading, optional and named arguments, ref, out and in, params, expression-bodied members, local functions, recursion','A small math helper library with tests you run by hand','methods'],
['f6','Strings and text','b','Strings are immutable; interpolation, verbatim and raw string literals; common string methods; StringBuilder; formatting numbers and dates; culture; char and Unicode','A text statistics tool: words, sentences, most common words','strings-and-text'],
['f7','Arrays and collections','b','Arrays, jagged and multidimensional arrays, List<T>, Dictionary<TKey,TValue>, HashSet<T>, Queue<T> and Stack<T>, collection expressions, indexes and ranges with ^ and ..','A console to-do list with priorities','arrays-and-collections'],
['f8','Exceptions and errors','b','try, catch and finally; throw; the exception hierarchy; exception filters with when; custom exceptions; the TryParse pattern and when not to throw','An input reader that never crashes on bad input','exceptions'],
['f9','Files, input and output','b','Console input and output, File and Path, streams, reading and writing text, JSON with System.Text.Json, using statements','A notes app that saves to a JSON file','files-and-io'],
['f10','Projects, packages and debugging','b','.csproj and .sln files, the dotnet CLI, NuGet packages, breakpoints, stepping, watch windows and the call stack, warnings as errors, analyzers','Find and fix five planted bugs in a broken program','projects-and-debugging']]},

{id:'o',num:'II',name:'Types and objects',tag:'OOP',blurb:'How C# models the world: classes, properties, inheritance, interfaces, structs, records and generics, plus null safety and pattern matching, which modern C# leans on heavily.',mods:[
['o1','Classes and objects','b','Fields and methods, constructors, this, object initializers, new, how two variables can point at one object','A bank account class with deposits and withdrawals','classes-and-objects'],
['o2','Properties and encapsulation','b','Access modifiers, auto-properties, init and required, readonly fields, computed properties, primary constructors','A Temperature type that refuses impossible values','properties-and-encapsulation'],
['o3','Static members and namespaces','b','Static fields, methods, classes and constructors; const vs static readonly; namespaces, file-scoped namespaces, using and global using','A configuration helper shared across a program','static-and-namespaces'],
['o4','Inheritance','i','Base classes and base(), protected, virtual, override and sealed, abstract classes, the members every object has: ToString, Equals and GetHashCode','A shape hierarchy that computes areas and draws itself','inheritance'],
['o5','Interfaces and polymorphism','i','Declaring and implementing interfaces, explicit implementation, default interface methods, IComparable<T> and IEnumerable<T>, interface or abstract class?','Swappable sorting and scoring strategies','interfaces-and-polymorphism'],
['o6','Structs, enums and value types','i','struct, readonly struct, enum and [Flags], default values, when a struct beats a class and when it hurts','A Vector2 type like the one in Unity','structs-and-enums'],
['o7','Records and equality','i','record class and record struct, positional records, with expressions, value equality vs reference equality, IEquatable<T>, == and ReferenceEquals','An immutable order model you can safely share','records-and-equality'],
['o8','Generics','i','Generic classes and methods, constraints with where, default(T), generic interfaces, covariance and contravariance with in and out','Your own Stack<T> and a Result<T> type for errors','generics'],
['o9','Nullability','i','int? and Nullable<T>, nullable reference types, ? and !, the compiler\'s null-state analysis, [NotNullWhen] and friends, turning it on in an old project','Make an old project null-safe, warning by warning','nullability'],
['o10','Pattern matching','i','is patterns, switch expressions, type, property, positional, relational and list patterns, and, or and not, discards','A command parser for a text adventure','pattern-matching'],
['o11','Operators, indexers and conversions','a','Operator overloading, implicit and explicit conversions, indexers, Deconstruct, custom ToString formats','A Money type that cannot add euros to dollars','operators-and-conversions']]},

{id:'a',num:'III',name:'Advanced C#',tag:'Advanced',blurb:'The features that make C# productive and fast: delegates, LINQ, async/await, threads, spans, reflection, source generators, interop and testing.',mods:[
['a1','Delegates and lambdas','i','Delegate types, Func, Action and Predicate, lambdas, closures and captured variables, method groups, static lambdas','A tiny rules engine built from lambdas','delegates-and-lambdas'],
['a2','Events','i','The event keyword, EventHandler<T>, subscribing and unsubscribing, why forgotten handlers leak memory, the observer pattern','A health system that raises events, game style','events'],
['a3','Iterators and IEnumerable','i','IEnumerable<T> and IEnumerator<T>, what foreach really calls, yield return and yield break, lazy and infinite sequences','Fibonacci, paging and file-line iterators','iterators'],
['a4','LINQ','i','Method and query syntax, Where, Select, OrderBy, GroupBy, Join and Aggregate, deferred vs immediate execution, multiple enumeration','Answer ten questions about a dataset of games','linq'],
['a5','Extension methods and fluent APIs','i','Extension methods, extension members in C# 14, writing your own LINQ operator, fluent builders','Your own WhereNot, Batch and Shuffle operators','extension-methods'],
['a6','Collections in depth','a','How List, Dictionary, HashSet and SortedDictionary are built and what each operation costs, PriorityQueue, immutable and frozen collections, concurrent collections','Benchmark the collections with BenchmarkDotNet','collections-in-depth'],
['a7','Resource management','a','IDisposable, using declarations, IAsyncDisposable, the dispose pattern, SafeHandle, a first look at finalizers','A file logger that always closes its file','resource-management'],
['a8','Async and await','a','Task and Task<T>, async and await, async all the way down, CancellationToken, exceptions in async code, ValueTask, async streams with IAsyncEnumerable','A downloader that fetches pages at once, with progress and cancel','async-await'],
['a9','Threads and parallelism','a','Thread, the thread pool, Parallel.For and PLINQ, lock and Interlocked, race conditions and deadlocks, Channels','A producer and consumer pipeline','threads-and-parallelism'],
['a10','Spans and fast memory','a','Span<T>, ReadOnlySpan<T> and Memory<T>, stackalloc, ref structs, ArrayPool<T>, writing code that does not allocate','A CSV parser that allocates nothing per row','spans-and-memory'],
['a11','Attributes and reflection','a','Built-in attributes, writing your own, Type and MemberInfo, reading and calling members at run time, what reflection costs, trimming caveats','A mini test runner that finds [Test] methods','attributes-and-reflection'],
['a12','Source generators and analyzers','a','Roslyn syntax trees and semantic models, incremental source generators, writing an analyzer and a code fix','A generator that writes ToString for marked types','source-generators'],
['a13','Unsafe code and interop','a','unsafe, pointers and fixed, P/Invoke and LibraryImport, function pointers, marshalling, calling a C library','Call a C function from C# and pass it a buffer','unsafe-and-interop'],
['a14','Testing','i','xUnit, Arrange-Act-Assert, theories and test data, fakes and mocks, testing async code, code coverage','A test suite for the bank account from Types 1','testing']]},

{id:'k',num:'IV',name:'Core: .NET underneath',tag:'Core',blurb:'What happens below your code: the runtime, IL, the JIT compiler, the garbage collector and what the compiler quietly writes for you. Each module says when you are ready for it.',mods:[
['k1','What .NET actually is','x','SDK vs runtime vs base class library, the CLR, CoreCLR, Mono and NativeAOT, .NET versions vs C# versions, the dotnet host','Trace what happens between typing dotnet run and Main starting','what-dotnet-is','Foundations 1'],
['k2','From C# to IL','x','Roslyn, assemblies and metadata, the evaluation stack, the common IL instructions, reading IL in ILSpy and SharpLab','Predict the IL for five snippets, then check','csharp-to-il','Foundations 5'],
['k3','Value types, reference types and boxing','x','Stack and managed heap, the object header and method table pointer, copying vs sharing, boxing and unboxing, what each costs','Count the allocations in a program, then remove them','value-reference','Types 6'],
['k4','The JIT compiler','x','When methods get compiled, tiered compilation, on-stack replacement, dynamic PGO, inlining, ReadyToRun and NativeAOT, reading the assembly it produces','Watch a hot loop get recompiled faster','the-jit','Core 2'],
['k5','The garbage collector','x','How allocation works, mark and compact, generations 0, 1 and 2, the large and pinned object heaps, workstation vs server GC, measuring pauses','Make a program pause, then make it stop pausing','garbage-collector','Core 3'],
['k6','Finalization and object lifetime','x','The finalization queue, resurrection, weak references, GC.KeepAlive, why Dispose exists','Prove an object lives longer than you think','finalization-and-lifetime','Advanced 7'],
['k7','The type system in the runtime','x','Method tables, virtual dispatch, interface dispatch, how generics are shared for reference types and specialised for value types','Measure virtual vs interface vs direct calls','runtime-type-system','Types 8'],
['k8','What the compiler writes for you','x','How foreach, using, lambdas, closures, iterators, records and string interpolation are lowered into plainer C#','Decompile your own code and explain every generated member','compiler-lowering','Advanced 3'],
['k9','How async really works','x','The async state machine, awaiters, SynchronizationContext, continuations and the thread pool, why async void is dangerous','Write an awaiter by hand','how-async-works','Advanced 8'],
['k10','Threads, memory model and locks','x','Managed vs OS threads, how the thread pool grows, volatile and memory barriers, how lock works, the Lock type','Break a lock-free counter, then fix it','memory-model-and-locks','Advanced 9'],
['k11','Assemblies, loading and trimming','x','How assemblies are found and loaded, AssemblyLoadContext, versioning, single-file apps, trimming and AOT compatibility','A plugin host that loads and unloads plugins','assemblies-and-loading','Core 4'],
['k12','Measuring performance','x','BenchmarkDotNet, dotnet-counters and dotnet-trace, PerfView, allocation profiling, reading a flame graph','Find and fix the slow part of a real program','measuring-performance','Core 5']]},

{id:'u',num:'V',name:'Applied: Unity and the web',tag:'Applied',optional:true,blurb:'Optional. C# where people use it every day: Unity games first, then web APIs, databases, desktop apps and shipping your work. Take any module once its prerequisites are done.',companion:{href:'https://naturallmgw.github.io/play-mode/',label:'Making games? Play Mode, the companion site, teaches Unity itself: characters, guns, enemies, menus and more, with links back here for the C# behind each lesson.'},mods:[
['u1','C# in Unity','i','How Unity runs C# (Mono and IL2CPP), the MonoBehaviour lifecycle, Awake, Start, Update and FixedUpdate, serialized fields, ScriptableObjects','A car controller with tunable settings','unity-basics','Types 4'],
['u2','Unity performance and memory','a','Unity\'s garbage collector and incremental mode, avoiding per-frame allocations, object pooling, NativeArray, the Profiler','Remove every per-frame allocation from a busy scene','unity-performance','Core 5'],
['u3','Coroutines and async in Unity','a','Coroutines (they are iterators), async and await with Awaitable, cancelling when an object is destroyed','A countdown, a spawner and a loading screen three ways','unity-coroutines-async','Advanced 8'],
['u4','Jobs, Burst and ECS','a','The job system, the Burst compiler, entities and components, why value types and data layout matter','Move ten thousand objects at a steady frame rate','jobs-burst-ecs','Advanced 10'],
['u5','Web APIs with ASP.NET Core','i','Minimal APIs, routing, dependency injection, middleware, configuration, validation','A high-score API for your game','aspnet-core-apis','Advanced 8'],
['u6','Databases with EF Core','i','DbContext, migrations, how LINQ becomes SQL, change tracking, the N+1 problem','Store the high scores in a real database','ef-core','Advanced 4'],
['u7','Desktop and cross-platform apps','i','WPF and WinUI, .NET MAUI and Avalonia, MVVM and data binding','A level editor for your game','desktop-apps','Types 5'],
['u8','Shipping your work','i','Publishing and single-file apps, NuGet packages, CI with GitHub Actions, containers, NativeAOT command-line tools','Publish a command-line tool and its package','shipping','Foundations 10']]},
];

export const ALL = T.flatMap((t) => t.mods.map((m) => ({ id: m[0], title: m[1], track: t.id, lesson: m[5] || null })));
