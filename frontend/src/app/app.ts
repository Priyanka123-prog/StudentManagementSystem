import { ChangeDetectorRef, Component, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  imports: [RouterOutlet,CommonModule, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit{
  protected readonly title = signal('StudentManagement');
  constructor(private http:HttpClient,private cd:ChangeDetectorRef){}
  isActive:boolean=true;
  result:string='';
  studentList =signal<any[]>([]);
  student:any={
    studentId:0,
    studentName:'',
    studentEmail:'',
    studentMobileNo:'',
    studentDOB:'',
    studentAddress:''
  };
  onSave(){
    this.http.post("https://localhost:7140/api/student",this.student).subscribe({
      next:(res:any)=>{
        debugger;
        this.result="student added successfully!!!";
        this.isActive = false;
        this.getStudents();
        this.clear();
        //this.result='';
      },
      error:(err:any)=>{
        debugger;
      }
    });
  }
  updateStudent(id:number){
     this.http.put(`https://localhost:7140/api/student/${id}`,this.student).subscribe({
      next:(res:any)=>{
          this.result="student updated successfully!!!";
          this.isActive = false;
          this.getStudents();
          this.clear();
          //this.result='';
      },
      error:(err:any)=>{
        debugger;
      }
     });
  }
  clear():void{
         this.student.studentName='';
         this.student.studentEmail='';
         this.student.studentAddress='';
         this.student.studentDOB='';
         this.student.studentMobileNo='';
  }
  findStudent(id:number){
    this.http.get(`https://localhost:7140/api/student/${id}`,this.student).subscribe({
      next:(res:any)=>{
        this.student.studentId= res.studentId;
        this.student.studentName=res.studentName;
        this.student.studentAddress= res.studentAddress;
        this.student.studentDOB=res.studentDOB;
        this.student.studentMobileNo=res.studentMobileNo;
        this.student.studentEmail=res.studentEmail;

         this.isActive = false;
         this.cd.detectChanges();
      },
      error:(err:any)=>{
        debugger;
      }
    });
  }
  deleteStudent(id:number){
    var confirmdata= confirm("Are you sure ? Do You really want to delete data? ");
        if(confirmdata){
          this.http.delete(`https://localhost:7140/api/student/${id}`,this.student).subscribe({
            next:(res:any)=>{
               this.result="student deleted successfully!!!";
               this.isActive = false;
               this.getStudents();
              // this.result='';
            },
            error:(err:any)=>{
              debugger;
            }
          });
        }
  }
  getStudents():void{
    this.http.get("https://localhost:7140/api/student").subscribe({
      next:(res:any)=>{
        debugger;
        this.studentList.set(res);
        this.isActive = true;
        this.cd.detectChanges();
      },
      error:(err:any)=>{
        debugger;
      }
    });
  }
  ngOnInit(): void {
    this.http.get("https://localhost:7140/api/student").subscribe({
      next:(res:any)=>{
        debugger;
        this.studentList.set(res);
        this.isActive = true;
        this.cd.detectChanges();
      },
      error:(err:any)=>{
        debugger;
      }
    });
  }
}
