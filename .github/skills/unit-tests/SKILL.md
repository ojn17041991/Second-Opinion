---
name: unit-tests
description: Write or refactor C# unit tests (xUnit, Moq, AAA) for a given scope.
disable-model-invocation: true
---

# Unit tests

1. Require a scope. It may be a solution, project, folder, class, or function. If the invocation does not include one, stop and ask for it; do not default to the whole repository.
2. Identify coverage targets in scope:
   - Include every public function or method that contains logic.
   - Include classes and records only when they contain logic of their own, such as validation, computed members, or non-trivial constructors. Do not write tests for classes or records that are only data.
   - Exclude trivial `get`, `set`, and `init` accessors and other compiler-generated defaults, unless they contain logic.
   - Do not target private or internal members directly. Cover them through public behaviour.
3. Classify each target:
   - **New function:** write new tests for it.
   - **Modified function:** review all existing tests for it, refactor them where needed, delete tests whose behaviour no longer exists, and add tests for new or changed paths.
   - **Deleted functionality:** delete its tests.
4. Place each test class at the mirrored path in the test project. For a source file at `Folder/SubFolder/MyClass.cs` with method `MyFunc`, create `Folder/SubFolder/MyClass/MyFuncTests.cs`. Use one test class per method following this naming convention.
5. Name each test using the `Method_Condition_Outcome` pattern.
6. Structure every test with Arrange, Act, and Assert, marked with `// Arrange`, `// Act`, and `// Assert` comments. Omit a section only when it is empty, such as a test with no setup.
7. Keep tests modular and single-purpose:
   - Each test checks one outcome: one return value, one exception, one side effect, or one interaction.
   - When one method is called in several ways, write a separate test for each outcome instead of combining assertions.
   - Keep each test independent of others. Do not share mutable state between tests.
   - When tests need the same setup, move it into a private helper method in the test class instead of repeating it in each test. Keep helpers focused on setup; do not put assertions in them.
8. Use `[Theory]` for input variants of a single outcome. A theory is one test whose cases all check the same outcome with different inputs, such as null, empty, whitespace, boundary, and valid payloads. It does not combine different outcomes. If a case asserts something different, it needs its own test. Use `[InlineData]` for simple values and `[MemberData]` for complex payloads. Use `[Fact]` for a single case. Do not repeat the same test body across separate facts when a theory fits.
9. When refactoring or deleting an existing test, the behaviour it checked must still be covered by a test somewhere, unless that behaviour was removed.
10. Cover each function's meaningful paths: valid input, each invalid input or guard clause, each branch, and each error path. Aim for complete coverage of those paths, not a coverage percentage.
11. Build and run only the affected test project while writing tests, for example `dotnet test <path-to-UnitTests-project>`. Use a filter for a single class when needed, for example `dotnet test --filter "FullyQualifiedName~PublishAsyncTests"`.
12. When the scope is finished, run all tests in every affected scope to ensure no other test cases have been broken as a side-effect.
13. Report in one brief sentence.
