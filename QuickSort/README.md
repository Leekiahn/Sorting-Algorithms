# 퀵 정렬 (Quick Sort)

기준값(pivot)을 하나 정하고, pivot보다 작거나 같은 값은 왼쪽, 큰 값은 오른쪽으로 나눈다(분할, partition).
그러면 pivot은 최종 자리에 확정된다. 왼쪽과 오른쪽 구간을 같은 방법으로 재귀 정렬한다 (분할 정복).

이 구현은 **로무토(Lomuto) 분할** 방식이고, **구간의 마지막 원소**를 pivot으로 쓴다.

## Public API

```csharp
public class QuickSort : ISortAlgorithm
{
    public SortingItem[] Sort(SortingItem[] items);
}
```

| 항목 | 내용 |
| --- | --- |
| 매개변수 | `items`: 정렬할 배열 |
| 반환값 | 정렬된 배열. **`items`와 같은 인스턴스** |
| 원본 변경 | ✅ `items`를 직접 정렬한다 (in-place) |

`Program.cs`에서는 다음과 같이 사용한다.

```csharp
// Main: 원본 데이터의 복사본을 넘긴다
RunSortTest("퀵 정렬", new QuickSort(), originalItems.ToArray());

// RunSortTest 내부
var sortedItems = sortAlgorithm.Sort(items); // sortedItems와 items는 같은 배열이고, 오름차순으로 정렬됨
```

## 복잡도

| 최선 | 평균 | 최악 | 추가 메모리 | 안정 정렬 |
| --- | --- | --- | --- | --- |
| O(n log n) | O(n log n) | O(n²) | O(log n) ~ O(n) | ❌ |

- **최악 O(n²)**: pivot이 계속 최솟값이나 최댓값으로 잡혀서 한쪽 구간만 1씩 줄어드는 경우다.
  이 구현은 마지막 원소를 pivot으로 쓰기 때문에 **이미 정렬된 입력이나 역순 입력**이 바로 최악의 경우가 된다.
- **추가 메모리**: 재귀 호출 스택이다. 평균 O(log n), 최악 O(n)이다.
  - 최악의 경우 재귀 깊이가 n까지 가서, 원소가 아주 많으면 `StackOverflowException`이 날 수 있다.
- **불안정 정렬**이다. 분할할 때 멀리 떨어진 원소끼리 교환한다.
- 개선 방법 (실무에서 많이 쓰는 방식):
  - pivot을 중간값(median-of-three)이나 무작위로 고르면 정렬된 입력에서도 O(n log n)을 유지한다.
  - 작은 구간은 삽입 정렬로 처리한다.
  - .NET의 `Array.Sort`는 이런 개선을 합친 **인트로 정렬**(퀵 + 힙 + 삽입)을 사용한다.

## 소요 시간 (난수 1000개)

`RunSortTest` 소요 시간: **0.245 ms** (6개 중 1위)

- 난수 입력에서는 6개 알고리즘 중 가장 빠르다. 추가 배열 없이 제자리에서 분할하고, 연속된 메모리를 앞에서부터 훑기 때문에 캐시 효율도 좋다.
- ⚠️ 하지만 `Program.cs`는 난수 입력만 측정한다. **이미 정렬된 입력이나 역순 입력**에서는 위의 최악의 경우(O(n²))가 되어 크게 느려진다.

> `Program.cs`를 한 번 실행한 결과다. 0~9999 범위의 같은 난수 데이터를 6개 알고리즘에 똑같이 넣었다.
> `Sort` 호출 한 번의 시간만 재고 첫 호출의 JIT 컴파일 시간도 포함되므로, 값은 실행할 때마다 달라진다. 전체 비교는 [루트 README](../README.md#실행-결과)에 있다.

## 정렬 과정

예시: `[5, 3, 8, 1, 6]`

### 분할(Partition) 한 번의 과정

`i`는 "pivot 이하 구간"의 끝, `j`는 지금 검사하는 원소다.

```
QuickSortRecursive(0, 4)   pivot = 6 (마지막 원소)

  [5   3   8   1  (6)]    i = -1
   j                      5 ≤ 6 → i = 0, items[0] ↔ items[0] (제자리)
       j                  3 ≤ 6 → i = 1, items[1] ↔ items[1] (제자리)
           j              8 > 6 → 그대로
               j          1 ≤ 6 → i = 2, items[2] ↔ items[3]
  [5   3   1   8  (6)]
               ↑___↑      마지막으로 pivot을 i + 1 자리(3)와 교환
  [5   3   1   6   8]
   └─ ≤ 6 ─┘  ✅  └> 6     pivot 6 확정 (index 3)
```

### 전체 재귀 흐름

```
                 [5  3  8  1  6]      pivot 6
                /               \
         [5  3  1]               [8]
          pivot 1                 (원소 1개 → 끝)
         /       \
       [ ]      [3  5]   ← 분할 후: [1 | 3 5]
                pivot 5
               /      \
             [3]      [ ]
```

```
분할 결과 순서대로 보면
  [5   3   8   1   6]
  [5   3   1   6   8]     pivot 6 확정
  [1   3   5   6   8]     pivot 1 확정
  [1   3   5   6   8]     pivot 5 확정   ✅ 정렬 완료
```
