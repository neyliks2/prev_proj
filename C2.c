// Задание 3
#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>

int main() {
    char symbol;

    printf("Enter symbol: ");
    scanf("%c", &symbol);

    if (symbol >= '0' && symbol <= '9') {
        printf("This is a number");
    }
    else if ((symbol >= 'A' && symbol <= 'Z') || (symbol >= 'a' && symbol <= 'z')) {
        printf("This is a letter");
    }
    else {
        printf("This is not a number and not a letter");
    }

    return 0;
}

// Задание 16
#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>

int main() {
    int number;

    do {
        printf("Enter positive number: ");
        scanf("%d", &number);

        if (number <= 0) {
            printf("Number should be positive!\n");
        }
    } while (number <= 0);

    printf("Positive number: %d", number);

    return 0;
}

// Задание 17
#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>

int main() {
    int N;

    printf("Enter number: ");
    scanf("%d", &N);

    printf("Even numbers from 1 to %d:\n", N);
    for (int i = 1; i <= N; i++) {
        if (i % 2 == 0) {
            printf("%d ", i);
        }
    }
    printf("\n");
    printf("Uneven numbers from 1 to %d:\n", N);
    for (int i = 1; i <= N; i++) {
        if (i % 2 != 0) {
            printf("%d ", i);
        }
    }

    return 0;
}

// Задание 18
#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>

int main() {
    int number;
    int factorial = 1;  

    printf("Enter number to find factorial: ");
    scanf("%d", &number);

    if (number < 0) {
        printf("Number is negative");
    }
    else {
        int i = 1;
        while (i <= number) {
            factorial *= i;
            i++;
        }

        printf("%d! = %d", number, factorial);
    }

    return 0;
}