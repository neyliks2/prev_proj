#include <stdio.h>
#include <stdlib.h>
#include <time.h>

#define N 10
int* find_first_null_el(int* arr);
void find_sum(int* arr, int* first_null);

int main() {
	srand(time_t(NULL));
	int arr[N];

	for (int i = 0; i < N; i++) {
		arr[i] = rand()%10;
		printf("%d ", arr[i]);
	}
	int* first_null = find_first_null_el(arr);
	printf("\nFirst null element address: %u \n", first_null);
	find_sum(arr, first_null);

	return 0;
}

int* find_first_null_el(int * arr) {
	for (int i = 0; i < N; i++) {
		if (*(arr + i) == 0) {
			return (arr + i);
		}
	}
	return nullptr;
}

void find_sum(int* arr, int* first_null) {
    int sum_left = 0;
    int sum_right = 0;
    
    for (int* ptr = arr; ptr < first_null; ptr++) {
        sum_left += *ptr;
    }

    for (int* ptr = first_null + 1; ptr < arr + N; ptr++) {
        sum_right += *ptr;
    }

    if (sum_left > sum_right) {
        printf("The sum of the elements before the first null element is greater: %d > %d\n", sum_left, sum_right);
    } 
else if (sum_right > sum_left) {
        printf("The sum of the elements after the first null element is greater: %d > %d\n", sum_right, sum_left);
    } 
	else {
        printf("The sum of the elements before and after the first null element are equal: %d = %d\n", sum_left, sum_right);
    }
}
