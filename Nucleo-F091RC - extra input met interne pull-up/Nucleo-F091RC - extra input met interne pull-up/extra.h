#include "stm32f091xc.h"
#include "stdbool.h"

#if !defined(EXTRA_DEFINED)
	#define EXTRA_DEFINED
	
	void InitExtra(void);
	bool ExtraActiveSW1(void);
	bool ExtraActiveSW2(void);
	bool ExtraActiveSW3(void);
	bool ExtraActiveSW4(void);
#endif
