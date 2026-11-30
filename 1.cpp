#include<stdio.h>
int sramoc(int k,int m)
{
	for(int i=m;;i=i+m)
	{
		int flag=1,t=i;
		while(t)
		{
			if(t%10>=k)
			{
				flag=0;
				break;
			}
			t=t/10; 
		}
		if(flag==1)
			return i;
	}
}
int main()
{
	int k,m;
	scanf("%d%d",&k,&m);
	printf("%d",sramoc(k,m));
}
