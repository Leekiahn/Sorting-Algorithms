# Sorting Algorithms

C#으로 구현한 정렬 알고리즘 모음입니다.    
공통 인터페이스를 사용해 여러 정렬 방법을 같은 입력으로 실행하고, 결과와 실행 시간을 비교할 수 있습니다.

## 포함된 알고리즘

| 알고리즘 | 평균 시간 | 최악 시간 | 추가 공간 | 안정 정렬 | 원본 배열 |
| --- | --- | --- | --- | --- | --- |
| [버블 정렬](./BubbleSort/README.md) | O(n²) | O(n²) | O(1) | 예 | 변경 |
| [선택 정렬](./SelectionSort/README.md) | O(n²) | O(n²) | O(1) | 아니요 | 변경 |
| [삽입 정렬](./InsertionSort/README.md) | O(n²) | O(n²) | O(1) | 예 | 변경 |
| [퀵 정렬](./QuickSort/README.md) | O(n log n) | O(n²) | 평균 O(log n), 최악 O(n) | 아니요 | 변경 |
| [병합 정렬](./MergeSort/README.md) | O(n log n) | O(n log n) | O(n) | 예 | 변경하지 않음 |
| [힙 정렬](./HeapSort/README.md) | O(n log n) | O(n log n) | O(1)* | 아니요 | 변경 |

> 힙 정렬 구현의 힙 조정은 재귀 방식이므로 호출 스택에 O(log n)의 공간을 사용합니다.
> 표의 추가 공간은 배열 공간 기준입니다.

각 알고리즘의 원리, 복잡도, 동작 예시는 알고리즘별 README에서 확인할 수 있습니다.

## 구현 및 사용

모든 알고리즘은 `ISortAlgorithm` 인터페이스의 `Sort` 메서드를 구현합니다. 원소는 `SortingItem.Value`를 기준으로 오름차순 정렬됩니다.

### Public API

| 항목 | 내용 |
| --- | --- |
| 메서드 | `SortingItem[] Sort(SortingItem[] items)` |
| 매개변수 | `items`: 정렬할 배열 |
| 반환값 | 정렬된 배열 |
| 원본 변경 | 병합 정렬: `items`를 그대로 두고 **새 배열**을 반환<br>그 외: `items`를 직접 정렬하고 **같은 인스턴스**를 반환 |

### Main: 알고리즘마다 같은 데이터의 복사본 전달

`Main`은 0 이상 10,000 미만의 난수로 `SortingItem` 1,000개를 만들고, 정렬 알고리즘마다 원본 배열의 복사본(`ToArray()`)을 `RunSortTest`에 전달합니다.    
따라서 각 알고리즘은 같은 데이터로 독립적으로 비교됩니다.

```csharp
static void Main(string[] args)
{
    var originalItems = CreateRandomItems(ITEM_COUNT, MAX_VALUE);

    RunSortTest("버블 정렬", new BubbleSort(), originalItems.ToArray());
    RunSortTest("선택 정렬", new SelectionSort(), originalItems.ToArray());
    RunSortTest("삽입 정렬", new InsertionSort(), originalItems.ToArray());
    RunSortTest("퀵 정렬", new QuickSort(), originalItems.ToArray());
    RunSortTest("병합 정렬", new MergeSort(), originalItems.ToArray());
    RunSortTest("힙 정렬", new HeapSort(), originalItems.ToArray());
}
```

### RunSortTest: 정렬 실행 및 결과 확인

`RunSortTest`는 알고리즘을 `ISortAlgorithm`으로 받아서 `Sort`를 호출합니다.    
정렬 전후 배열의 처음과 마지막 10개 값을 출력하고, 결과 원소 개수, 오름차순 정렬 여부, 정렬 호출 시간을 표시합니다.

```csharp
private static void RunSortTest(string displayName, ISortAlgorithm sortAlgorithm, SortingItem[] items)
{
    Console.WriteLine($"{displayName} 알고리즘: {sortAlgorithm.GetType().Name} -------------------------------");
    Console.WriteLine($"[정렬 전] {FormatPreview(items)}");

    // 병합 정렬처럼 원본을 수정하지 않고 새 배열을 반환하는 알고리즘도 있으므로, 반환값으로 결과를 확인한다.
    var stopwatch = Stopwatch.StartNew();
    var sortedItems = sortAlgorithm.Sort(items);
    stopwatch.Stop();

    Console.WriteLine($"[정렬 후] {FormatPreview(sortedItems)}");
    Console.WriteLine($"개수: {sortedItems.Length}");
    Console.WriteLine($"정렬 확인: {(IsSortedAscending(sortedItems) ? "성공" : "실패")}");
    Console.WriteLine($"소요 시간: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");
    Console.WriteLine();
}
```

병합 정렬은 정렬된 새 배열을 반환하고, 그 외 구현은 입력 배열을 직접 정렬합니다.    
`RunSortTest`는 결과를 항상 `Sort`의 반환값(`sortedItems`)으로 확인하므로, 두 방식을 같은 코드로 검증할 수 있습니다.

### 실행 결과

알고리즘 하나당 다음 형식으로 출력됩니다.

```
버블 정렬 알고리즘: BubbleSort -------------------------------
[정렬 전] 8349, 2802, 6022, 1383, 580, 2003, 5876, 7848, 6578, 9919 ... 5283, 9856, 8115, 9928, 9902, 7194, 5177, 956, 306, 6913
[정렬 후] 7, 18, 44, 54, 61, 66, 82, 82, 93, 94 ... 9903, 9912, 9919, 9923, 9928, 9943, 9960, 9969, 9982, 9983
개수: 1000
정렬 확인: 성공
소요 시간: 2.677 ms
```

같은 실행에서 여섯 알고리즘의 소요 시간을 빠른 순으로 정리하면 다음과 같습니다.    
여섯 알고리즘 모두 `정렬 확인: 성공`입니다.

| 순위 | 알고리즘 | 소요 시간 |
| --- | --- | --- |
| 1 | [퀵 정렬](./QuickSort/README.md) | 0.245 ms |
| 2 | [힙 정렬](./HeapSort/README.md) | 0.313 ms |
| 3 | [병합 정렬](./MergeSort/README.md) | 0.415 ms |
| 4 | [삽입 정렬](./InsertionSort/README.md) | 0.840 ms |
| 5 | [선택 정렬](./SelectionSort/README.md) | 1.373 ms |
| 6 | [버블 정렬](./BubbleSort/README.md) | 2.677 ms |

> `Program.cs`를 한 번 실행한 결과입니다. `RunSortTest`는 `Sort` 호출 한 번의 시간만 재고, 그 시간에는 첫 호출의 JIT 컴파일 시간도 들어갑니다.
> 따라서 값과 순위는 실행할 때마다 조금씩 달라질 수 있습니다.

### 새 알고리즘 추가

1. 새 폴더에 `ISortAlgorithm`을 구현한 클래스를 만듭니다.
2. `Main`에 `RunSortTest("표시 이름", new 새알고리즘(), originalItems.ToArray());` 한 줄을 추가합니다.

`RunSortTest`는 `ISortAlgorithm`에만 의존하므로 수정할 필요가 없습니다.

공통 인터페이스(`ISortAlgorithm`), 데이터 타입(`SortingItem`), 교환 도우미(`SortHelper`)는 루트에 있고, 각 알고리즘 구현은 해당 폴더에 있습니다.
