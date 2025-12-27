-- base de datos blog
create database if not exists blog_mys character set utf8mb4 collate utf8mb4_spanish_ci;;
use blog_mys;


-- tabla: roles
create table roles (
	id int auto_increment primary key not null,
	nombre varchar(30) not null,
	descripcion varchar(255) null,
	fecha_creacion datetime not null default current_timestamp,
	fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
	activo smallint not null default 1
);

-- tabla: usuarios
create table usuarios (
	id int auto_increment primary key not null,
	nombre varchar(100) not null,
	documento varchar(30) null,
	documento_numero varchar(30) null,
	direccion varchar(100) null,
	telefono varchar(100) null,
	email varchar(100) null,
	login varchar(100) null,
	clave varchar(255) null,
	fecha_creacion datetime not null default current_timestamp,
	fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
	activo smallint not null default 1
);

-- tabla: usuarios_roles (para asignar múltiples roles a un usuario)
create table usuarios_roles (
      usuario_id int not null,
      rol_id int not null,
      primary key (usuario_id, rol_id),
      foreign key (usuario_id) references usuarios(id),
      foreign key (rol_id) references roles(id)
);

-- tabla: parametros
create table parametros (
    id int auto_increment primary key not null,
    categoria varchar(50) not null,
    codigo varchar(50) not null,
    valor varchar(200) not null,
    orden int default 0,
    descripcion varchar(100) null,
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1,
    index idx_categoria (categoria)
);






-- tabla: categorias
create table categorias (
    id int auto_increment primary key not null,
    nombre varchar(50) not null,
    descripcion varchar(255) null,
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1
);

-- tabla: blogs
create table blogs (
    id int auto_increment primary key not null,
    id_usuario int not null,
    id_categoria int not null,
    titulo varchar(200) not null,
    contenido text not null, -- contenido amplio del blog
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1,
    constraint fk_blogs_usuarios foreign key (id_usuario) references usuarios(id),
    constraint fk_blogs_categorias foreign key (id_categoria) references categorias(id)
);

-- tabla: comentarios
create table comentarios (
    id int auto_increment primary key not null,
    id_blog int not null,
    id_usuario int not null,
    contenido text not null, -- contenido amplio de contenido del comentario
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1,
    constraint fk_comentarios_blogs foreign key (id_blog) references blogs(id),
    constraint fk_comentarios_usuarios foreign key (id_usuario) references usuarios(id)
);

-- tabla: likes
create table likes (
    id int auto_increment primary key not null,
    id_usuario int not null,
    id_blog int null,  -- Para likes en blogs
    id_comentario int null,  -- Para likes en comentarios
    tipo varchar(20) not null,  -- 'blog' o 'comentario'
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1,
    constraint fk_likes_usuarios foreign key (id_usuario) references usuarios(id),
    constraint fk_likes_blogs foreign key (id_blog) references blogs(id),
    constraint fk_likes_comentarios foreign key (id_comentario) references comentarios(id),
    unique key unique_like (id_usuario, id_blog, id_comentario)  -- Evita likes duplicados
);

-- tabla: tags para (etiquetas para blogs, facilitando búsquedas y categorización adicional)
create table tags (
    id int auto_increment primary key not null,
    nombre varchar(50) not null unique,
    descripcion varchar(200) null,
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1
);

-- Tabla intermedia para relacionar blogs con tags (muchos a muchos)
create table blog_tags (
    id int auto_increment primary key not null,
    id_blog int not null,
    id_tag int not null,
    fecha_creacion datetime not null default current_timestamp,
    fecha_actualizacion datetime not null default current_timestamp on update current_timestamp,
    activo smallint not null default 1,
    constraint fk_blog_tags_blogs foreign key (id_blog) references blogs(id),
    constraint fk_blog_tags_tags foreign key (id_tag) references tags(id),
    unique key unique_blog_tag (id_blog, id_tag)
);
