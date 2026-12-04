import { Injectable , inject, } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Paciente} from './paciente.models';
import { Observable } from 'rxjs'; 

import {environment} from '../environments/environment.development';
@Injectable({
  providedIn: 'root'
})
export class PacientesServiceService {

  http = inject(HttpClient);

  urlbackend = environment.urlbackend+'/api';

  constructor() { }

  public savePaciente(paciente:any){

    return this.http.post(this.urlbackend+'/paciente',paciente)
  }

  public getpacientes(){
    return this.http.get<Paciente[]>(this.urlbackend+'/paciente');
  }

}
