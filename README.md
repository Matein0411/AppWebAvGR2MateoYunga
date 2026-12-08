Repositorio del curso de Apliaciones Web Avanzadas 2026B.

## PoliMusic V4

1. Copia `WebServicePoliMusicV4/ConnectionStrings.example.config` como `WebServicePoliMusicV4/ConnectionStrings.config` y configura la conexión a tu base existente `BDD_PoliMusic`. Si usas el contenedor local, verifica el puerto publicado en Docker.
2. Abre `SlnAppPoliMusic.slnx` en Visual Studio y ejecuta `WebServicePoliMusicV4` y `WebAppPoliMusicV4` con IIS Express.
3. Abre el [servicio SOAP](http://localhost:60043/WebServiceSong.asmx) o el [catálogo](https://localhost:44357/Song).
