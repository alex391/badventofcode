#include "grid.c"

int main()
{
	auto grid = grid_new_from_file("input.txt");

	isize s_x = 0;
	for (; s_x < grid->width; s_x++) {
		if (grid_get(grid, s_x, 0) == 'S') {
			break;
		}
	}
	grid_set(grid, s_x, 0, '|');

	i32 *buckets = calloc(grid->width, sizeof(i32));

	buckets[s_x] = 1;

	for(isize y = 0; y < grid->height; y++) {
		for (isize x = 0; x < grid->width; x++) {
			i16 grid_value = grid_get(grid, x, y);
			panic_if_equal_line(grid_value, -1, __LINE__);
			i16 up = grid_get(grid, x + ORDINAL_DIRECTIONS[NORTH].x, y + ORDINAL_DIRECTIONS[NORTH].y);
			if (up != '|') {
				continue;
			}
			if (grid_value == '.') {
				// copy down
				grid_set(grid, x, y, '|');
			}
			if (grid_value == '^') {
				// copy to left and right
				grid_set(grid, x + ORDINAL_DIRECTIONS[EAST].x, y + ORDINAL_DIRECTIONS[EAST].y, '|');
				grid_set(grid, x + ORDINAL_DIRECTIONS[WEST].x, y + ORDINAL_DIRECTIONS[WEST].y, '|');
				// add bucket for this column to left and right
				if (x > 0) {
					buckets[x - 1] += buckets[x];
				}
				if (x < grid->width - 1) {
					buckets[x + 1] += buckets[x];
				}
			}
		}
	}

	i64 splits_count = 0;
	for (isize i = 0; i < grid->width; i++) {
		splits_count += buckets[i];
	}
	grid_free(grid);
	free(buckets);
	printf(Pi64, splits_count);
}
