#include <windows.h>  
#include <iostream>
#include <thread>
#include <ctime>
using namespace std;

void gotoXY(int x, int y)
{
	COORD coord;
	coord.X = x;
	coord.Y = y;
	SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), coord);
}

int matrix[11][20];
void Paint(int x, int y)
{
	if (y < 20 & y >= -0)
	{
		matrix[x][y] = 1;

	}
}

void Reset() {
	for (int j = 0; j < 20; j++)
	{
		for (int i = 1; i < 10; i++)
		{
			matrix[i][j] = 0;
		}
	}
}

class Obstacle {
public:
	Obstacle()
	{
		xPos = 5;
		yPos = -3;

	}
	int xPos;
	int yPos;

	void appear()
	{
		if (yPos == 20)
		{
			int random = rand() % 3;
			if (random == 0)
			{
				xPos = 2;
			}
			else if (random == 1)
			{
				xPos = 5;
			}
			else if (random == 2)
			{
				xPos = 8;
			}
			yPos = -3;
		}
	}

	void draw()
	{
		Paint(xPos, yPos);
		Paint(xPos - 1, yPos + 1);
		Paint(xPos + 1, yPos + 1);
		Paint(xPos, yPos + 1);
		Paint(xPos, yPos + 2);
		Paint(xPos - 1, yPos + 3);
		Paint(xPos + 1, yPos + 3);
		Paint(xPos, yPos + 3);
	}

	void move()
	{
		yPos++;
	}

};

class My_car {
public:
	int xPos;
	int yPos;
	My_car()
	{
		xPos = 2;
		yPos = 16;
	}

	void draw()
	{
		Paint(xPos, yPos);
		Paint(xPos - 1, yPos + 1);
		Paint(xPos + 1, yPos + 1);
		Paint(xPos, yPos + 1);
		Paint(xPos, yPos + 2);
		Paint(xPos - 1, yPos + 3);
		Paint(xPos + 1, yPos + 3);
		Paint(xPos, yPos + 3);
	}
	void goLeft()
	{
		if (xPos == 8)
		{
			xPos -= 3;
		}
		else if (xPos == 5)
		{
			xPos -= 3;
		}
	}

	void goRight()
	{
		if (xPos == 2)
		{
			xPos += 3;
		}
		else if (xPos == 5)
		{
			xPos += 3;
		}
	}

	void checkCollusion(Obstacle* EC, bool* running)
	{
		if (EC->xPos == xPos & EC->yPos > 13)
		{
			*running = false;
		}
	}
};

void myListener(My_car* c) {
	while (1) {
		if (GetAsyncKeyState(VK_LEFT) & (0x8000 != 0))
		{
			c->goLeft();
		}
		else if (GetAsyncKeyState(VK_RIGHT) & (0x8000 != 0))
		{
			c->goRight();
		}
	}
}

void startGame()
{
	int counter = 0;
	My_car mycar = My_car();
	Obstacle myObstacle = Obstacle();
	thread Thread(myListener, &mycar);
	bool running = true;
	while (running) {
		Reset();
		myObstacle.appear();
		myObstacle.draw();
		myObstacle.move();
		mycar.draw();
		mycar.checkCollusion(&myObstacle, &running);
		for (int j = 0; j < 20; j++)
		{
			for (int i = 0; i < 11; i++)
			{
				if (i == 0 | i == 10)
				{
					gotoXY(i, j);
					cout << ".";
				}
				else if (matrix[i][j] == 1)
				{
					gotoXY(i, j);
					cout << "|";
				}
				else
				{
					gotoXY(i, j);
					cout << " ";
				}
				counter++;
			}
		}
		if (counter < 20000)
		{
			Sleep(50);
			cout << "      level 1";
		}
		else if (counter > 20000 && counter < 40000)
		{
			Sleep(40);
			cout << "      level 2";
		}
		else if (counter > 40000 && counter < 60000)
		{
			Sleep(30);
			cout << "      level 3";
		}
		else if (counter > 60000 && counter < 80000)
		{
			Sleep(20);
			cout << "      level 4";
		}
		else if (counter > 80000 && counter < 100000)
		{
			Sleep(10);
			cout << "      level 5";
		}
		else if (counter > 100000 && counter < 200000)
		{
			Sleep(7);
			cout << "      level 6";
		}
		else
		{
			Sleep(2);
			cout << "      last level";
		}
	}
	Sleep(1000);
	system("cls");
	cout << "GAME OVER!!!" << endl;
	cout << "Your record: " << counter;
	Sleep(10000);
	Thread.detach();
}

int main()
{
	srand(time(NULL));
	startGame();
	return 0;
}