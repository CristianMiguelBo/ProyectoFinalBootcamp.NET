# Diet.NET

## Objetivo del proyecto
Desarrollar una plataforma web que permita a los usuarios organizar su alimentación de forma sencilla y personalizada, facilitando la creación, gestión y planificación semanal de recetas según sus preferencias y hábitos.

## Descripción 

La web permite crear y editar recetas, clasificarlas por tipo de comida, marcarlas como favoritas y asignarlas a un calendario semanal. Incluye un sistema de perfil de usuario, autogenerador de plan semanal, su gestión visual y una interfaz accesible e intuitiva orientada a mejorar la experiencia y la constancia del usuario en su alimentación.

# Capturas de pantalla

Login / Registro
<div>
  <img src="https://github.com/user-attachments/assets/b0e04715-86ff-4ce6-939e-54619bf74181" alt="Login" width="47%" />
  <img src="https://github.com/user-attachments/assets/f4a33d2f-e1fa-4758-9902-caa5069f1459" alt="Registrar" width="47%" />
</div>
<br>
Inicio <br>
<p align="center"> <img src="https://github.com/user-attachments/assets/b51b1f71-720b-402e-b8ba-a9a9f3fe55d1" alt="Inicio" width="100%" /> </p>

Calendario
<p align="center"> <img src="https://github.com/user-attachments/assets/5027dcbe-e358-442c-9515-bca9544aa300" alt="Calendario Screenshot" width="100%" /> </p>

Publicar Receta
<p align="center"><img src="https://github.com/user-attachments/assets/bccced5d-8379-4841-ac69-1005a19678b6" alt="Publicacion Screenshot" width="100%" /> </p>

Detalle Receta
<p align="center"><img src="https://github.com/user-attachments/assets/47163b87-8a0d-405d-8ac5-4701716f4915" alt="Detalle Receta Screenshot" width="100%" /> </p>

Mapa
<p align="center"> <img src="https://github.com/user-attachments/assets/06b2238b-2dd6-4ac7-afdf-0d331cef9ea1" alt="Mapa Screenshot" width="100%" /> </p>

Perfil
<p align="center"> <img src="https://github.com/user-attachments/assets/852b3aad-547b-403b-8512-e32d755c2248" alt="Perfil Screenshot" width="100%" /> </p>

Editar Perfil
<p align="center"> <img src="https://github.com/user-attachments/assets/6389a702-8232-4884-af29-bb467ff0ffb1" alt="Editar perfil Screenshot" width="100%" /> </p>

# Frontend

## Instalación y despliegue
Clonar el repositorio:

https://github.com/CristianMiguelBo/ProyectoFinalBootcamp.NET.git

## Tecnologías
Frameworks: asp.NET, Entity Framework

Herramientas / Arquitecturas: MVC, DALs, Linq, POO, Serialización de JSONS

Diseño: Dia diagramas, Canva, Figma

Lenguajes:	CSS, JavaScript, Html, C#

Mapas:	Leaflet

Gestión: Trello

Control de versiones:	GitHub

# Backend

## Arquitectura
El backend está desarrollado con ASP.NET Core MVC, siguiendo una arquitectura por capas que separa claramente responsabilidades:
<ul>
  <li>Controllers: gestionan las peticiones HTTP y la lógica de flujo.</li>
  <li>ViewModels: agrupan y transforman los datos necesarios para cada vista.</li>
  <li>DAL (Data Access Layer): encapsula el acceso a datos y la lógica CRUD.</li>
  <li>Entity Framework Core: ORM utilizado para la persistencia y relaciones entre entidades.</li>
  <li>Base de datos relacional con relaciones entre usuarios, recetas y planificación semanal.</li>
</ul>
Esta estructura facilita la escalabilidad, el mantenimiento y la reutilización del código.

## Lógica de negocio
<ul>
  <li>Usuarios: gestión de sesión, edición de perfil, validación de email único y actualización de contraseña.</li>
  <li>Recetas: creación, edición y eliminación de recetas con ingredientes, pasos, tipos de comida, tiempos e imagen.</li>
  <li>Favoritos: sistema para marcar recetas como favoritas y mostrarlas junto a las recetas propias del usuario.</li>
  <li>Planificador semanal:</li>
  <ul>
    <li>Generación automática del PlanSemanal por semana y usuario.</li>
    <li>Creación de EntradasPlan por día y tipo de comida.</li>
    <li>Asignación y eliminación de recetas por slot (día + tipo de comida).</li>
    <li>Navegación entre semanas con control de fechas.</li>
  </ul>
  <li>Validaciones: uso de DataAnnotations, ModelState y AntiForgeryToken en formularios.</li>
</ul>

## Persistencia de datos
<ul>
  <li>Entity Framework Core gestiona las entidades y relaciones:</li>
  <ul>
    <li>Usuario</li>
    <li>Receta</li>
    <li>PlanSemanal</li>
    <li>EntradaPlan</li>
    <li>Ingredientes, tipos de comida y favoritos</li>
  </ul>
  <li>Uso de LINQ para filtrado por usuario, semana y tipo de comida.</li>
  <li>Carga controlada de relaciones mediante Include() para optimizar consultas.</li>
</ul>
      
## Gestión de archivos
<ul>
  <li>Subida de imágenes para recetas y perfil de usuario.</li>
  <li>Validación básica de formato (JPG, PNG, WEBP).</li>
</ul>

## Seguridad
<ul>
  <li>Contraseñas almacenadas mediante hash + salt.</li>
  <li>Protección de formularios con AntiForgeryToken.</li>
  <li>Acceso a datos filtrado por usuario autenticado mediante sesión.</li>
</ul>

## Equipo

¿Tienes dudas o quieres saber más sobre el proyecto?

Puedes contactar a las desarrolladoras a través de sus perfiles profesionales:

<table style="width:100%; border-collapse: collapse; border: none; text-align:center;">
  <tr>
    <td style="border: none; padding: 10px;">
      <b>Néstor Rodríguez</b><br>
      <a href="https://www.linkedin.com/in/n%C3%A9stor-rodr%C3%ADguez-castro-987a761b3/"><img src="https://img.shields.io/badge/LinkedIn-%230077B5?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"/></a>
      <a href="https://github.com/nestor97" target="_blank"><img src="https://img.shields.io/badge/GitHub-%2312100E?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/></a>
    </td>
    <td style="border: none; padding: 10px;">
      <b>Sergi Foix</b><br>
      <a href="https://www.linkedin.com/in/sergi-foix-lobo/"><img src="https://img.shields.io/badge/LinkedIn-%230077B5?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"/></a>
      <a href="https://github.com/sefo234z"><img src="https://img.shields.io/badge/GitHub-%2312100E?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/></a>
    </td>
    <td style="border: none; padding: 10px;">
      <b>Cristian Miguel</b><br>
      <a href="https://www.linkedin.com/in/cristian-miguel-bo-88784223a/"><img src="https://img.shields.io/badge/LinkedIn-%230077B5?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"/></a>
      <a href="https://github.com/CristianMiguelBo"><img src="https://img.shields.io/badge/GitHub-%2312100E?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/></a>
    </td>
    <td style="border: none; padding: 10px;">
      <b>Carmen P. Perez</b><br>
      <a href="https://www.linkedin.com/in/carmenppc89/"><img src="https://img.shields.io/badge/LinkedIn-%230077B5?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"/></a>
      <a href="https://github.com/carmenppc89"><img src="https://img.shields.io/badge/GitHub-%2312100E?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/></a>
    </td>
  </tr>
</table>

