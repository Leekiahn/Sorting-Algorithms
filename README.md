# Sorting Algorithms

C#으로 구현한 정렬 알고리즘 6종을 같은 데이터로 실행해서 결과와 소요 시간을 비교합니다.

## 알고리즘

| 알고리즘 | 평균 | 최악 | 추가 공간 | 안정 정렬 | 소요 시간 |
| --- | --- | --- | --- | --- | --- |
| [퀵 정렬](./QuickSort/README.md) | O(n log n) | O(n²) | O(log n) ~ O(n) | ❌ | 0.245 ms |
| [힙 정렬](./HeapSort/README.md) | O(n log n) | O(n log n) | O(1)* | ❌ | 0.313 ms |
| [병합 정렬](./MergeSort/README.md) | O(n log n) | O(n log n) | O(n) | ✅ | 0.415 ms |
| [삽입 정렬](./InsertionSort/README.md) | O(n²) | O(n²) | O(1) | ✅ | 0.840 ms |
| [선택 정렬](./SelectionSort/README.md) | O(n²) | O(n²) | O(1) | ❌ | 1.373 ms |
| [버블 정렬](./BubbleSort/README.md) | O(n²) | O(n²) | O(1) | ✅ | 2.677 ms |

> 소요 시간: `Program.cs` 1회 실행, 난수 1,000개. JIT 시간이 포함되어 실행할 때마다 달라집니다.    
> \* 힙 정렬은 `Heapify`가 재귀라서 호출 스택 O(log n)을 씁니다.

## Public API

모든 알고리즘은 `ISortAlgorithm`을 구현하고, `SortingItem.Value` 기준 오름차순으로 정렬합니다.

| 항목 | 내용 |
| --- | --- |
| 메서드 | `SortingItem[] Sort(SortingItem[] items)` |
| 매개변수 | `items`: 정렬할 배열 |
| 반환값 | 정렬된 배열 |
| 원본 변경 | 병합 정렬: `items`를 그대로 두고 **새 배열**을 반환<br>그 외: `items`를 직접 정렬하고 **같은 인스턴스**를 반환 |

## 실행 (Program.cs)

`Main`이 난수 1,000개를 만들고, 알고리즘마다 복사본을 `RunSortTest`에 넘깁니다.    
`RunSortTest`는 병합 정렬까지 같은 방식으로 검증하기 위해 결과를 `Sort`의 반환값으로 확인합니다.

```csharp
// Main
RunSortTest("퀵 정렬", new QuickSort(), originalItems.ToArray());

// RunSortTest
var sortedItems = sortAlgorithm.Sort(items);
```

```
버블 정렬 알고리즘: BubbleSort -------------------------------
[정렬 전] 8349, 2802, 6022, 1383, 580, 2003, 5876, 7848, 6578, 9919 ... 5283, 9856, 8115, 9928, 9902, 7194, 5177, 956, 306, 6913
[정렬 후] 7, 18, 44, 54, 61, 66, 82, 82, 93, 94 ... 9903, 9912, 9919, 9923, 9928, 9943, 9960, 9969, 9982, 9983
개수: 1000
정렬 확인: 성공
소요 시간: 2.677 ms
```

새 알고리즘은 `ISortAlgorithm`을 구현하고 `Main`에 `RunSortTest` 한 줄만 추가하면 됩니다.
