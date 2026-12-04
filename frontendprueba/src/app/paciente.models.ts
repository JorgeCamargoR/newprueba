export class Paciente{
    constructor(
   public tipo_documento:string,
   public  numero_documento:string,
   public  nombre_paciente:string,
   public  fecha_nacimiento:string,
   public  correo_electronico:string,
   public  genero:string,
   public direccion:string,
   public numero_telefono:string,
   public activo:string
    ){}
}

export interface Pacientes{
    id:BigInteger,
    tipo_documento:string,
    numero_documento:string,
    nombre_paciente:string,
    fecha_nacimiento:string,
    correo_electronico:string,
    genero:string,
    direccion:string,
    numero_telefono:string,
    activo:string
}

