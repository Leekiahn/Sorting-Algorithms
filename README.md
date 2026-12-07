# Sorting Algorithms

C#으로 구현한 정렬 알고리즘 모음입니다. 공통 인터페이스를 사용해 여러 정렬 방법을 같은 입력으로 실행하고, 결과와 실행 시간을 비교할 수 있습니다.

## 포함된 알고리즘

| 알고리즘 | 평균 시간 | 최악 시간 | 추가 공간 | 안정 정렬 | 원본 배열 |
| --- | --- | --- | --- | --- | --- |
| [버블 정렬](./BubbleSort/README.md) | O(n²) | O(n²) | O(1) | 예 | 변경 |
| [선택 정렬](./SelectionSort/README.md) | O(n²) | O(n²) | O(1) | 아니요 | 변경 |
| [삽입 정렬](./InsertionSort/README.md) | O(n²) | O(n²) | O(1) | 예 | 변경 |
| [퀵 정렬](./QuickSort/README.md) | O(n log n) | O(n²) | 평균 O(log n), 최악 O(n) | 아니요 | 변경 |
| [병합 정렬](./MergeSort/README.md) | O(n log n) | O(n log n) | O(n) | 예 | 변경하지 않음 |
| [힙 정렬](./HeapSort/README.md) | O(n log n) | O(n log n) | O(1)* | 아니요 | 변경 |

> 힙 정렬 구현의 힙 조정은 재귀 방식이므로 호출 스택에 O(log n)의 공간을 사용합니다. 표의 추가 공간은 배열 공간 기준입니다.

각 알고리즘의 원리, 복잡도, 동작 예시는 알고리즘별 README에서 확인할 수 있습니다.

## 실행

.NET 10 SDK가 설치되어 있는지 확인한 뒤 저장소 루트에서 실행합니다.

```bash
dotnet run
```

프로그램은 0 이상 10,000 미만의 난수로 `SortingItem` 1,000개를 만들고, 여섯 알고리즘을 차례로 실행합니다. 각 결과에서 처음과 마지막 원소 일부, 원소 개수, 오름차순 정렬 여부, 측정된 실행 시간을 출력합니다.

## 구현 및 사용

모든 알고리즘은 `ISortAlgorithm` 인터페이스의 `Sort` 메서드를 구현합니다. 원소는 `SortingItem.Value`를 기준으로 오름차순 정렬됩니다.

```csharp
using SortingAlgorithms;

SortingItem[] items =
[
    new SortingItem(5),
    new SortingItem(3),
    new SortingItem(8),
    new SortingItem(1)
];

ISortAlgorithm algorithm = new QuickSort();
SortingItem[] sortedItems = algorithm.Sort(items);

Console.WriteLine(string.Join(", ", sortedItems.Select(item => item.Value)));
// 1, 3, 5, 8
```

병합 정렬은 정렬된 새 배열을 반환하고, 그 외 구현은 입력 배열을 직접 정렬합니다. 어떤 알고리즘을 사용하든 결과를 `Sort`의 반환값으로 받으면 동일한 방식으로 정렬된 배열을 사용할 수 있습니다.

공통 인터페이스와 데이터 타입은 루트에 있고, 각 알고리즘 구현은 해당 폴더에 있습니다.
