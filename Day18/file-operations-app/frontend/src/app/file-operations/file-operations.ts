import { Component } from '@angular/core';
import { FileService } from '../file';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-file-operations',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatInputModule,
    MatCardModule,
    MatSelectModule
  ],
  templateUrl: './file-operations.html',
  styleUrls: ['./file-operations.css']
})
export class FileOperations {
  newFileName = '';
  fileContent = '';
  selectedFile = '';
  status = '';
  files: string[] = [];

  constructor(private fileService: FileService, private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.getFileList();
  }

  getFileList(): void {
  this.fileService.getFiles().subscribe({
    next: (response) => {
      console.log('API Response:', response); // Debug log
      this.files = response.files || [];
      if (this.files.length > 0) {
        this.selectedFile = this.files[0]; // Auto-select first file
      }
    },
    error: (err) => {
      console.error('Error:', err);
      this.showStatus('Error loading files');
    }
  });
}

  writeFile(): void {
    if (!this.selectedFile && !this.newFileName) {
      this.showStatus('Please select a file or enter a new file name');
      return;
    }

    const filename = this.newFileName || this.selectedFile;
    this.fileService.writeFile(filename, this.fileContent).subscribe({
      next: () => {
        this.showStatus('File written successfully');
        this.getFileList();
        if (this.newFileName) {
          this.selectedFile = this.newFileName;
          this.newFileName = '';
        }
      },
      error: () => this.showStatus('Error writing file')
    });
  }

  readFile(): void {
    if (!this.selectedFile) {
      this.showStatus('Please select a file');
      return;
    }

    this.fileService.readFile(this.selectedFile).subscribe({
      next: (response) => {
        this.fileContent = response.content;
        this.showStatus('File read successfully');
      },
      error: () => this.showStatus('Error reading file')
    });
  }

  deleteFile(): void {
    if (!this.selectedFile) {
      this.showStatus('Please select a file');
      return;
    }

    this.fileService.deleteFile(this.selectedFile).subscribe({
      next: () => {
        this.showStatus('File deleted successfully');
        this.selectedFile = '';
        this.fileContent = '';
        this.getFileList();
      },
      error: () => this.showStatus('Error deleting file')
    });
  }

  showStatus(message: string): void {
    this.status = message;
    this.snackBar.open(message, 'Close', { duration: 3000 });
  }
}