#include "stm32f091xc.h"
#include "stdbool.h"
#include "buttons.h"

// Extra knop(pen) als input initialiseren.
void InitExtra(void)
{
	// Clock voor GPIOC inschakelen.
	RCC->AHBENR = RCC->AHBENR | RCC_AHBENR_GPIOCEN;	
	
	// Clock voor GPIOF inschakelen.
	RCC->AHBENR = RCC->AHBENR | RCC_AHBENR_GPIOFEN;
	
	// Clock voor GPIOB inschakelen.
	RCC->AHBENR = RCC->AHBENR | RCC_AHBENR_GPIOBEN;
	
	// Pin met drukknop verbonden, op input zetten. Tijdens de demo
	// was dat op PC3...
	GPIOC->MODER = GPIOC->MODER & ~GPIO_MODER_MODER3;
	
	// Pull-up inschakelen voor PC3.
	GPIOC->PUPDR = GPIOC->PUPDR | GPIO_PUPDR_PUPDR3_0;
	
	// was dat op PC2...
	GPIOC->MODER = GPIOC->MODER & ~GPIO_MODER_MODER2;
	
	// Pull-up inschakelen voor PC2.
	GPIOC->PUPDR = GPIOC->PUPDR | GPIO_PUPDR_PUPDR2_0;
	
	// was dat op PF1...
	GPIOF->MODER = GPIOF->MODER & ~GPIO_MODER_MODER1;
	
	// Pull-up inschakelen voor PF1.
	GPIOF->PUPDR = GPIOF->PUPDR | GPIO_PUPDR_PUPDR1_0;
	
	// was dat op PB11...
	GPIOB->MODER = GPIOB->MODER & ~GPIO_MODER_MODER11;
	
	// Pull-up inschakelen voor PB11.
	GPIOB->PUPDR = GPIOB->PUPDR | GPIO_PUPDR_PUPDR11_0;
}

bool ExtraActiveSW1(void)
{
	// Extra actie PC3f?
	if((GPIOC->IDR & GPIO_IDR_3) != GPIO_IDR_3)
			return true;
	else
			return false;
}
	
bool ExtraActiveSW2(void)
{
	// Extra actie PC2
	if((GPIOC->IDR & GPIO_IDR_2) != GPIO_IDR_2)
			return true;
	else
			return false;
}

bool ExtraActiveSW3(void)
{
	// Extra actie PF1
	if((GPIOF->IDR & GPIO_IDR_1) != GPIO_IDR_1)
			return true;
	else
			return false;
}

bool ExtraActiveSW4(void)
{
	// Extra actie PB11
	if((GPIOB->IDR & GPIO_IDR_11) != GPIO_IDR_11)
			return true;
	else
			return false;
}		

