/* #7
	int n, sum, s;

	printf("Введите целое число: ");
	scanf("%d", &n);

	sum = (n / 100) + (n / 10 % 10) + (n % 10);
	s = (n + n) / (n / 10);

	if (n >= 10 && n <= 99)
		printf("Сумма цифр числа: %d\n", sum);
	if (n >= 100 && n <= 999)
		printf("S равно %d", s);
	if (n >= 1000 && n <= 9999)
		if (n % 2 == 0)
			printf("Число чётное");
		else
			printf("Число нечётное");*/

/*  #6
	float kurs;
	int rub_amount;

	printf("Введите количество для перевода в рубли: ");
	scanf("%d", &rub_amount);

	printf("Введите курс доллара: ");
	scanf("%f", &kurs);

	float dollars_to_rubles = rub_amount * kurs;

	printf("Доллары в рубли: %f\n", dollars_to_rubles);\
*/


/* 	#5
	int k;
	
	printf("Введите кол-во прошедших секунд с начала суток: ");
	scanf("%d", &k);

	int hour = k % 3600;

	printf("Кол-во прошедших секунд с начала часа: %d\n", hour); */

/* #4
	int deg;
	const float PI = 3.1415926;

	printf("Enter degrees: ");
	scanf("%d", &deg);

	float rad = deg * (PI / 180);

	printf("Radians: %.2f\n", rad);
*/

/* 	#3
	int a, b;
	float c, cost;

	printf("First half of the month: ");
	scanf("%d", &a);
	printf("Second half of the month: ");
	scanf("%d", &b);
	printf("Cost of 1 KWh: ");
	scanf("%f", &c);

	cost = (a * c) + (b * c);

	printf("Total cost: %f\n", cost); */

/* 	#2
	int number;

	printf("Enter number: ");
	scanf("%d", &number);

	int sum = (number / 100) + (number / 10 % 10) + (number % 10);

	printf("Sum of all numbers: %d\n", sum); */

/* 	#1
	int a, b, perim;

	printf("First side: ");
	scanf("%d", &a);
	printf("Second side: ");
	scanf("%d", &b);

	perim = 2 * (a + b);

	printf("Sum of all sides: %d", perim); */

/* 	printf("Hello, World!\nThe world is yours!");
	printf("Wake up, Neo...\nThe Matrix has you...\nFollow the white rabbit...");
	printf("S.Holmes:\n51 grad 31\'25.48\" N\n0 grad 9\'29.93\" W");
*/