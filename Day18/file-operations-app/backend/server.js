const express = require('express');
const bodyParser = require('body-parser');
const cors = require('cors');
const fs = require('fs');
const path = require('path');

const app = express();
const PORT = 3000;

// Middleware
app.use(cors());
app.use(bodyParser.json());

// Serve files from the 'files' directory
const filesDir = path.join(__dirname, 'files');
if (!fs.existsSync(filesDir)) {
    fs.mkdirSync(filesDir);
}

// API Endpoints
app.post('/api/write', (req, res) => {
    const { filename, content } = req.body;
    if (!filename || !content) {
        return res.status(400).json({ status: 'error', message: 'Filename and content are required' });
    }

    try {
        fs.writeFileSync(path.join(filesDir, filename), content);
        res.json({ status: 'success', message: 'File written successfully' });
    } catch (err) {
        res.status(500).json({ status: 'error', message: 'Error writing file' });
    }
});

app.get('/api/read/:filename', (req, res) => {
    const filename = req.params.filename;
    try {
        const content = fs.readFileSync(path.join(filesDir, filename), 'utf8');
        res.json({ status: 'success', content });
    } catch (err) {
        res.status(404).json({ status: 'error', message: 'File not found' });
    }
});

app.delete('/api/delete/:filename', (req, res) => {
    const filename = req.params.filename;
    try {
        fs.unlinkSync(path.join(filesDir, filename));
        res.json({ status: 'success', message: 'File deleted successfully' });
    } catch (err) {
        res.status(404).json({ status: 'error', message: 'Error deleting file' });
    }
});

app.get('/api/files', (req, res) => {
    try {
        const files = fs.readdirSync(filesDir);
        res.json({ status: 'success', files });
    } catch (err) {
        res.status(500).json({ status: 'error', message: 'Error reading directory' });
    }
});

// Start server
app.listen(PORT, () => {
    console.log(`Server running on http://localhost:${PORT}`);
});