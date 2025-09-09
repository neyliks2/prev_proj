// Вариант 5, 20
// 1

#include <stdio.h>
#include <stdlib.h>
#include <time.h>

#define N1 10
#define N2 15

int find_min_index(float arr[], int size) {
    int min_index = 0;
    for (int i = 1; i < size; i++) {
        if (arr[i] < arr[min_index]) {
            min_index = i;
        }
    }
    return min_index;
}

float calculate_mean(float arr[], int start, int size) {
    float sum = 0;
    int count = 0;
    for (int i = start; i < size; i++) {
        sum += arr[i];
        count++;
    }
    return (count > 0) ? sum / count : 0;
}

int main() {
    srand(time(NULL));

    float A[N1], B[N2];

    for (int i = 0; i < N1; i++) {
        A[i] = (float)(rand() % 100) / 10;
    }
    for (int i = 0; i < N2; i++) {
        B[i] = (float)(rand() % 100) / 10;
    }

    int min_index_A = find_min_index(A, N1);
    int min_index_B = find_min_index(B, N2);

    float mean_A = calculate_mean(A, min_index_A + 1, N1);
    float mean_B = calculate_mean(B, min_index_B + 1, N2);

    if (mean_A > mean_B) {
        printf("Mean of the second part of A is bigger: %.2f\n", mean_A);
    }
    else if (mean_B > mean_A) {
        printf("Mean of the second part of B is bigger: %.2f\n", mean_B);
    }
    else {
        printf("Mean of both A and B is equal: %.2f\n", mean_A);
    }

    return 0;
}

// 2

#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <windows.h>

#define N 5
#define M 5

void randomMatrix(int matrix[N][M], int rows, int cols) {
    for (int i = 0; i < rows; i++) {
        for (int j = 0; j < cols; j++) {
            matrix[i][j] = rand() % 100 + 1;
        }
    }
}

void printMatrix(int matrix[N][M], int rows, int cols) {
    HANDLE hConsole = GetStdHandle(STD_OUTPUT_HANDLE);
    for (int i = 0; i < rows; i++) {
        SetConsoleTextAttribute(hConsole, 2);

        for (int j = 0; j < (cols - i); j++) {
            printf("%3d ", matrix[i][j]);
        }

        SetConsoleTextAttribute(hConsole, 7);

        for (int j = (cols - i); j < cols; j++) {
            printf("%3d ", matrix[i][j]);
        }

        printf("\n");

        int minInColoredPart = matrix[i][0];
        for (int j = 1; j < (cols - i); j++) {
            if (matrix[i][j] < minInColoredPart) {
                minInColoredPart = matrix[i][j];
            }
        }
        printf("Minimum number in the colored area %d: %d\n", i + 1, minInColoredPart);
    }
}

int main() {
    srand(time(NULL));

    int matrix[N][M];

    randomMatrix(matrix, N, M);

    printMatrix(matrix, N, M);

    return 0;
} 