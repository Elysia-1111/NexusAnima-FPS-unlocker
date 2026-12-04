#include <windows.h>
/* An initialized arena makes room in this owned fixture's on-disk image for
   profile signatures. It never loads or executes any real game code. */
static volatile BYTE arena[0x6000000]={1};
int WINAPI WinMain(HINSTANCE instance,HINSTANCE previous,LPSTR command,int show)
{
    if(!arena[0])return 1;
    Sleep(30000);
    return 0;
}
