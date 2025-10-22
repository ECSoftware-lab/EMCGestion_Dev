# EMCGestion_Dev  es uno de los microservicios del proyecto , no esta en produccion todavia pero funciona OK 

El proyecto completo es 

uno o varios FrontEnd el FrontEnd Determina la company
el FrontEnd peticiona a una API Gateway  la api gateway peticiona contro los servicios de productos, usuarios, compra etc 
Este es el de usuarios , a su ves este usa un microservicios de address desarrollado con gRPC address.proto

Los email se envian con RabitMQ usando MastTransit 
Las confi de la compnay se cachaean con Redis 
BuildingBlock es un proyecto shared y tambien esta como submodulo en el proyecto global 
se uso MediaTR en pipeline 
Se uso patron de Strategy en la decicion de como se crea el tipo de person 

PD: if dirty code por que es una vercion local de uso personal que esta en proceso no productivo 
