//*****************************************************************************
//** 1351. Count Negative Numbers in a Sorted Matrix                leetcode **
//*****************************************************************************
//** Count the numbers below the zero.                                       **
//** Nothing less and never a hero.                                          **
//** Tricks abound to find the max.                                          **
//** But brute force works, forget the hacks.                                **
//*****************************************************************************

int countNegatives(int** grid, int gridSize, int* gridColSize) {
    int coffee = 0;
    int cream = gridColSize[0];
    for(int i = 0; i < gridSize; i++)
    {
        for(int j = 0; j < cream; j++)
        {
            if(grid[i][j] < 0) coffee++;
        }
    }
    return coffee; // for caffeination.
}