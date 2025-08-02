//*****************************************************************************
//** 2561. Rearranging Fruits                                       leetcode **
//*****************************************************************************
//** Two methods, the commented out top code only works for small sets       **
//*****************************************************************************


/*
#define MAX_VAL 100001

int cmp(const void* a, const void* b)
{
    return (*(int*)a - *(int*)b);
}

long long minCost(int* basket1, int basket1Size, int* basket2, int basket2Size)
{
    int apples[MAX_VAL] = {0};
    int oranges[MAX_VAL] = {0};
    int i, x, mi = INT_MAX;

    for (i = 0; i < basket1Size; i++)
    {
        apples[basket1[i]]++;
        oranges[basket2[i]]++;
        if (basket1[i] < mi)
        {
            mi = basket1[i];
        }
        if (basket2[i] < mi)
        {
            mi = basket2[i];
        }
    }

    int* swapList = (int*)malloc(sizeof(int) * basket1Size * 2);
    int swapCount = 0;

    for (i = 1; i < MAX_VAL; i++)
    {
        int diff = apples[i] - oranges[i];
        if (diff % 2 != 0)
        {
            free(swapList);
            return -1;
        }

        diff = abs(diff) / 2;
        for (int j = 0; j < diff; j++)
        {
            swapList[swapCount++] = i;
        }
    }

    qsort(swapList, swapCount, sizeof(int), cmp);

    long long retval = 0;
    for (i = 0; i < swapCount / 2; i++)
    {
        int cost = swapList[i] < (mi * 2) ? swapList[i] : (mi * 2);
        retval += cost;
    }

    free(swapList);
    return retval;
}
*/
typedef struct {
    int key;  
    int count;  
    UT_hash_handle hh;
} HashEntry;

int cmp(const void* a, const void* b)
{
    return (*(int*)a - *(int*)b);
}

long long minCost(int* basket1, int basket1Size, int* basket2, int basket2Size)
{
    HashEntry* map = NULL;
    HashEntry* e;
    int mi = INT_MAX;

    for (int i = 0; i < basket1Size; i++)
    {
        HASH_FIND_INT(map, &basket1[i], e);
        if (!e)
        {
            e = (HashEntry*)malloc(sizeof(HashEntry));
            e->key = basket1[i];
            e->count = 0;
            HASH_ADD_INT(map, key, e);
        }
        e->count++;
        if (basket1[i] < mi) mi = basket1[i];
    }

    for (int i = 0; i < basket2Size; i++)
    {
        HASH_FIND_INT(map, &basket2[i], e);
        if (!e)
        {
            e = (HashEntry*)malloc(sizeof(HashEntry));
            e->key = basket2[i];
            e->count = 0;
            HASH_ADD_INT(map, key, e);
        }
        e->count--;
        if (basket2[i] < mi) mi = basket2[i];
    }

    int* swapList = (int*)malloc(sizeof(int) * (basket1Size + basket2Size));
    int swapCount = 0;

    HashEntry *current, *tmp;
    HASH_ITER(hh, map, current, tmp)
    {
        if (current->count % 2 != 0)
        {
            HASH_CLEAR(hh, map);
            free(swapList);
            return -1;
        }

        int half = abs(current->count) / 2;
        for (int i = 0; i < half; i++)
        {
            swapList[swapCount++] = current->key;
        }
    }

    qsort(swapList, swapCount, sizeof(int), cmp);

    long long retval = 0;
    for (int i = 0; i < swapCount / 2; i++)
    {
        int cost = swapList[i] < mi * 2 ? swapList[i] : mi * 2;
        retval += cost;
    }

    HASH_ITER(hh, map, current, tmp)
    {
        HASH_DEL(map, current);
        free(current);
    }
    free(swapList);

    return retval;
}