-- =============================================
-- Migración: Agregar columna url_imagen a tabla blogs
-- Fecha: 2025-12-26
-- Descripción: Agregar campo opcional para almacenar URL de imagen de portada del blog
-- =============================================

USE blog_mys;

-- Agregar columna url_imagen a la tabla blogs
ALTER TABLE blogs
ADD COLUMN url_imagen VARCHAR(500) NULL
COMMENT 'URL de la imagen de portada del blog'
AFTER contenido;

-- Verificar que la columna se agregó correctamente
DESCRIBE blogs;
