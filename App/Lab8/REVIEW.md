## Фрагмент 1

```csharp
public async void NotifyAsync(string email)
{
    await _smtp.SendAsync(email);   // может бросить SmtpException
}

// вызов:
try { NotifyAsync("user@example.com"); }
catch (Exception ex) { _logger.LogError(ex, "Не отправили письмо"); }
```

Ошибка в работе с исключениями. Так как NotifyAsync не возвращает Task, возможный Exception не будет перехвачен, из-за чего может упасть всё приложение. Для корректной работы нужно поменять void на Task и await'ить его

## Фрагмент 2

```csharp
public IActionResult GetUser(int id)
{
    var user = _repository.LoadUserAsync(id).Result;
    return Ok(user);
}
```

Result аггрегирует исключения в одно AggregateException. Это усложняет логику вышестоящего кода. Лучше использовать GetAwaiter().GetResult()

## Фрагмент 3

```csharp
public void WarmupCache(string[] urls)
{
    Parallel.ForEach(urls, url =>
    {
        var html = _http.GetStringAsync(url).GetAwaiter().GetResult();
        _cache.Set(url, html);
    });
}
```

Parallel.ForEach используется для CPU-bound задач. Тут же задача I/O-bound. Стоит переписать с помощью ForEachAsync, что также позволит использовать await вместо GetAwaiter().GetResult()

## Фрагмент 4

```csharp
public async Task ChargeAsync(decimal amount, CancellationToken ct)
{
    // _throttler это SemaphoreSlim
    try
    {
        await _throttler.WaitAsync(ct);
        await _gateway.SendAsync(amount, ct);
    }
    finally
    {
        _throttler.Release();
    }
}
```

Тут может быть лишнее освобождение семафора. Если WaitAsync отменится по токену, то семафор не захватиться, но в блоке finally мы его всегда освобождаем, что нарушает логику. Лучше вынести WaitAsync до блока try
