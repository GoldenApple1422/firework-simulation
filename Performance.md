### Prep Lab Results (before any improvement)
Number of Fireworks	  -  Debug Time (ms)	-                Release Time (ms)
50 -	                    1ms to add, 29ms to complete -	1ms to add, 27ms to complete
25	-                    0ms to add, 11ms to complete -	0ms to add, 10ms to complete

## Improvements

##### Improvement 1: Adding Parallel.ForEach to FireworkEnvironment
```
public void Update()
    {
+      Parallel.ForEach(Fireworks, f => f.Update());  
-      foreach (IFirework f in Fireworks)
-        {
-            f.Update();
-        }
    }
```
![alt text](image-2.png)
![alt text](image-3.png)

**In debug time, the results were slighty better, however in release the results where worse. I think this is because the number of fireworks are so little, that Parallel.ForEach is creating more work than necessary, and because Release is doing more optimization, which does more work then the fireworks**

##### Improvement 2: Adding Vector Operators to Particle class

![alt text](image-4.png)
![alt text](image-5.png)

**I do not think this made substantial improvement, but it did make the code cleaner**