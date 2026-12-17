# Сравнение Class, Struct, Record и RecordStruct

## Массовое обновление

Замер работы:
```text
ProductClassDiscountTask:
        Runs: 100
        Mean duration: 5.929264
        Total collections: 0
ProductStructDiscountTask:
        Runs: 100
        Mean duration: 9.691397
        Total collections: 0
ProductRecordDiscountTask:
        Runs: 100
        Mean duration: 15.525684000000002
        Total collections: 2
ProductRecordStructDiscountTask:
        Runs: 100
        Mean duration: 10.621523999999999
        Total collections: 0
```

В сравнении видно, что лучшее время показывает Class. Это связано с in-place изменением поля. Struct занимает больше времени из-за необходимости копировать значение дважды(сначала в переменную, потом обратно в массив). Record Struct отстаёт из-за дополнительного вызова на `with`. Худшее время показывает Record из-за затрат на выделение и очистку памяти(было сделано 2 очистки)

## Массовое сравнение

Замер работы:
```text
ProductClassEqualityTask:
        Runs: 100
        Mean duration: 13.755699
        Total collections: 0
ProductStructEqualityTask:
        Runs: 100
        Mean duration: 106.945728
        Total collections: 52
ProductRecordEqualityTask:
        Runs: 100
        Mean duration: 18.04156
        Total collections: 0
ProductRecordStructEqualityTask:
        Runs: 100
        Mean duration: 28.35314
        Total collections: 0
```

Лучшее время снова показывает Class. По умолчанию здесь происходит сравнение по ссылке - достаточно дешёвая операция, но из-за этого мы не можем сравнивать различные объекты. Далее идут Record и Record Struct с реализованным сравнением. Record Struct дополнительно тратит время на копирование, что увеличивает время. Struct показал худшее время и количество сборок. Это связано с боксингом типа для проверки по умолчанию

## Контрольные вопросы

1. Компилятор подставляет вместо `with` вызов метода копирования с переопределением полей. На Record дополнительно вызывается скрытый конструктор для выделения памяти
2. См. Массовое сравнение
3. Конструктор Record Struct не выделяет память под объект на куче, в отличие от Record
