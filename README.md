# Bug-Fix Utilities

Small, dependency-free C# and JavaScript utilities for bug patterns that show up again and again in production .NET + React applications.

> Original sample code only — no confidential or client data.

## Contents

- [`BugFixUtilities.cs`](./BugFixUtilities.cs) — C# helpers
- [`bugFixUtilities.js`](./bugFixUtilities.js) — JavaScript helpers

## Bug patterns covered

| Bug | Fix |
|---|---|
| `NullReferenceException` on optional fields | Null-safe trimming / default values |
| Invalid date strings crashing parsing | `DateTime.TryParse` with a safe fallback |
| Duplicate rows after a join / double submit | De-duplicate by key before saving |
| API call fails on a transient network error | Retry with exponential backoff |
| React search fires on every keystroke | Debounce the input handler |
| Money rounding differences | `decimal` + explicit `MidpointRounding` |

## Example (C#)

```csharp
public static async Task<T> RetryAsync<T>(
    Func<Task<T>> action, int maxAttempts = 3)
{
    for (var attempt = 1; ; attempt++)
    {
        try { return await action(); }
        catch (Exception) when (attempt < maxAttempts)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(200 * attempt));
        }
    }
}
```

## Example (JavaScript)

```js
export const debounce = (fn, delay = 300) => {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => fn(...args), delay);
  };
};
```

## Author

Ashish Kumar Singh — .NET & React Developer, Greater Noida.
