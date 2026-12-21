docker run - d --name employee-redis -p 6379:6379 redis:7-alpine
 
docker ps
 
docker exec -it employee-redis redis-cli ping
 
