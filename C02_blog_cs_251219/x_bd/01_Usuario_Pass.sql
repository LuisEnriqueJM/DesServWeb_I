-- 1. base de datos: blog_mys
USE blog_mys

-- 2. Crear un usuario=luis + password=password
CREATE USER 'luisblog'@'localhost' IDENTIFIED BY 'passwordblog';
-- 3. Asignar privilegios
GRANT ALL PRIVILEGES ON blog_mys.* TO 'luisblog'@'localhost';
-- 4. Aplicar los cambios
FLUSH PRIVILEGES;


-- 5. Consultar usuario creado
SELECT * FROM mysql.user

-- 6. Eliminar usuario creado
DROP USER 'luisblog'@'localhost';

-- 7. Verificar los privilegios
-- SHOW GRANTS FOR 'luisblog'@'localhost';

-- 8. Si las tablas de mysql estan corruptas: 
-- Error 176 "Read page with wrong checksum" desde el manejador de la tabla Aria
-- mientras puedes usar:
-- usuario = root
-- Password = ""
-- "DefaultConnection": "Server=localhost;Database=blog_mys;User=root;Password=;"




/*
	ademas en application.yaml
	definimos username y password
*/
spring:
  application:
    name: BD_Examen1
  datasource:
    url: jdbc:mysql://localhost:3306/blog_mys
    username: ${username} = luisblog | usamos directamente los valores para probar que funciona
    password: ${password} = passwordblog | usamos directamente los valores para probar que funciona
    driver-class-name: com.mysql.cj.jdbc.Driver
  jpa:
    show-sql: false
    hibernate:
      ddl-auto: update
    properties:
      hibernate:
        dialect: org.hibernate.dialect.MySQLDialect

server:
  port: 8080
