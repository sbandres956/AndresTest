***Arquitectura Propuesta***
Arquitectura mediante paatron de diseño CQRS y MediatR

***Librerias Utilizadas***
- MediatR: se utiliza para la centralizacion de recursos y asi poder utilizar los commands y querys de CQRS  sin necesidad de inyectarlo directamente
- InMemory: como manejo de BDD
- Autofac: para manejo de inyeccion de dependencias

***Como Retornar la decicion***
Agregaria un nuevo campo de decicion sobre el dto de respuesta con lo cual ya se notificaria la respuesta del credito del cliente o el score del cliente


***Manejo de errores***
Implementacion de Logs informativos y encapsulamiento de errores para su posterior seguimiento

***Test Unitarios***
Utilizaria uso de Mocks para simular los procesos exitosos como los erroneos y su funncionalidad 