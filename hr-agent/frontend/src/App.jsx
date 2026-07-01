import React, { useState, useEffect, useRef } from 'react';
import axios from 'axios';

const API_BASE = 'http://localhost:8000';

export default function App() {
  const [activeTab, setActiveTab] = useState('list'); // 'list' or 'upload'
  const [documents, setDocuments] = useState([]);
  const [uploadQueue, setUploadQueue] = useState([]); // Array of { file, name, size, progress, status, message }
  const [isLoading, setIsLoading] = useState(false);
  const [dragActive, setDragActive] = useState(false);
  const [globalMessage, setGlobalMessage] = useState(null); // { type, text }
  
  const fileInputRef = useRef(null);

  // Fetch documents on mount and tab switch
  useEffect(() => {
    fetchDocuments();
  }, [activeTab]);

  const showGlobalMessage = (text, type = 'success') => {
    setGlobalMessage({ text, type });
    setTimeout(() => setGlobalMessage(null), 5000);
  };

  const fetchDocuments = async () => {
    setIsLoading(true);
    try {
      const response = await axios.get(`${API_BASE}/documents`);
      setDocuments(response.data);
    } catch (error) {
      console.error('Error fetching documents:', error);
      showGlobalMessage('Failed to load document registry from backend.', 'error');
    } finally {
      setIsLoading(false);
    }
  };

  const deleteDocument = async (id) => {
    if (!window.confirm('Are you sure you want to delete this document? This action cannot be undone.')) {
      return;
    }
    try {
      await axios.delete(`${API_BASE}/documents/${id}`);
      showGlobalMessage('Document deleted successfully.');
      fetchDocuments();
    } catch (error) {
      console.error('Error deleting document:', error);
      showGlobalMessage('Failed to delete the document.', 'error');
    }
  };

  // Drag & drop handlers
  const handleDrag = (e) => {
    e.preventDefault();
    e.stopPropagation();
    if (e.type === 'dragenter' || e.type === 'dragover') {
      setDragActive(true);
    } else if (e.type === 'dragleave') {
      setDragActive(false);
    }
  };

  const handleDrop = (e) => {
    e.preventDefault();
    e.stopPropagation();
    setDragActive(false);
    
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      processFiles(Array.from(e.dataTransfer.files));
    }
  };

  const handleFileChange = (e) => {
    if (e.target.files && e.target.files.length > 0) {
      processFiles(Array.from(e.target.files));
    }
  };

  // Validates file types and adds to upload queue
  const processFiles = (files) => {
    const allowedExtensions = ['pdf', 'docx', 'txt'];
    const validFiles = [];
    const invalidFiles = [];

    files.forEach(file => {
      const ext = file.name.split('.').pop().toLowerCase();
      if (allowedExtensions.includes(ext)) {
        validFiles.push({
          file,
          name: file.name,
          size: (file.size / 1024).toFixed(1) + ' KB',
          progress: 0,
          status: 'queued', // queued, uploading, success, skipped, error
          message: ''
        });
      } else {
        invalidFiles.push(file.name);
      }
    });

    if (invalidFiles.length > 0) {
      showGlobalMessage(
        `Skipped ${invalidFiles.length} file(s) with unsupported formats: ${invalidFiles.join(', ')}. Only PDF, DOCX, and TXT are supported.`,
        'error'
      );
    }

    if (validFiles.length > 0) {
      setUploadQueue(prev => [...prev, ...validFiles]);
      // Trigger uploads for new valid files
      validFiles.forEach(item => {
        uploadFileItem(item);
      });
    }
  };

  const uploadFileItem = async (item) => {
    const formData = new FormData();
    formData.append('files', item.file);

    // Update state to uploading
    setUploadQueue(prev => prev.map(q => 
      q.name === item.name ? { ...q, status: 'uploading' } : q
    ));

    try {
      const response = await axios.post(`${API_BASE}/upload-documents`, formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        },
        onUploadProgress: (progressEvent) => {
          const percent = Math.round((progressEvent.loaded * 100) / progressEvent.total);
          setUploadQueue(prev => prev.map(q => 
            q.name === item.name ? { ...q, progress: percent } : q
          ));
        }
      });

      const uploadResult = response.data.results[0]; // Since we upload one by one
      
      setUploadQueue(prev => prev.map(q => {
        if (q.name === item.name) {
          return {
            ...q,
            progress: 100,
            status: uploadResult.status === 'skipped' ? 'skipped' : 'success',
            message: uploadResult.message
          };
        }
        return q;
      }));

    } catch (error) {
      console.error('Error uploading file:', item.name, error);
      setUploadQueue(prev => prev.map(q => 
        q.name === item.name ? { 
          ...q, 
          status: 'error', 
          message: error.response?.data?.detail || 'Upload failed.' 
        } : q
      ));
    }
  };

  const triggerFileInput = () => {
    fileInputRef.current.click();
  };

  const clearQueue = () => {
    setUploadQueue([]);
  };

  // Helper to format date strings
  const formatDate = (dateString) => {
    if (!dateString) return '-';
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  return (
    <div className="min-h-screen bg-slate-50 text-slate-800 antialiased font-sans">
      {/* Top Header Section */}
      <header className="bg-gradient-to-r from-blue-700 via-indigo-700 to-purple-800 text-white shadow-lg">
        <div className="max-w-7xl mx-auto px-6 py-6 flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <div className="flex items-center space-x-3">
              <span className="bg-white/20 p-2 rounded-lg backdrop-blur-md">
                <svg className="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                </svg>
              </span>
              <h1 className="text-2xl font-bold tracking-tight">HR Document Agent</h1>
            </div>
            <p className="text-blue-100 text-sm mt-1">Manage documents, keep registry metadata, and track version history in real time.</p>
          </div>
          
          <div className="flex items-center bg-white/10 p-1.5 rounded-xl border border-white/10 backdrop-blur-sm self-start md:self-auto">
            <button
              onClick={() => setActiveTab('list')}
              className={`px-4 py-2 rounded-lg font-medium text-sm transition-all duration-200 ${
                activeTab === 'list' 
                  ? 'bg-white text-indigo-900 shadow-md scale-102' 
                  : 'text-white hover:bg-white/5'
              }`}
            >
              Document Registry
            </button>
            <button
              onClick={() => setActiveTab('upload')}
              className={`px-4 py-2 rounded-lg font-medium text-sm transition-all duration-200 ${
                activeTab === 'upload' 
                  ? 'bg-white text-indigo-900 shadow-md scale-102' 
                  : 'text-white hover:bg-white/5'
              }`}
            >
              Upload Desk
            </button>
          </div>
        </div>
      </header>

      {/* Main Content Area */}
      <main className="max-w-7xl mx-auto px-6 py-8">
        {/* Global Toast Alert */}
        {globalMessage && (
          <div className={`mb-6 p-4 rounded-xl shadow-md flex items-start space-x-3 border animate-pulse ${
            globalMessage.type === 'error' 
              ? 'bg-rose-50 border-rose-200 text-rose-800' 
              : 'bg-emerald-50 border-emerald-200 text-emerald-800'
          }`}>
            <span className="mt-0.5">
              {globalMessage.type === 'error' ? (
                <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 20 20"><path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clipRule="evenodd"></path></svg>
              ) : (
                <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 20 20"><path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clipRule="evenodd"></path></svg>
              )}
            </span>
            <p className="text-sm font-medium">{globalMessage.text}</p>
          </div>
        )}

        {activeTab === 'list' ? (
          <div className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
            {/* Table Header Filter controls */}
            <div className="px-6 py-5 border-b border-slate-200 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
              <div>
                <h2 className="text-lg font-semibold text-slate-900">Registered Documents</h2>
                <p className="text-slate-500 text-sm">List of all active HR manuals, policies, and files saved in SQLite.</p>
              </div>
              <button 
                onClick={fetchDocuments}
                className="flex items-center justify-center space-x-2 px-4 py-2 border border-slate-300 rounded-lg hover:bg-slate-50 text-slate-700 text-sm font-medium transition duration-200"
              >
                <svg className={`w-4 h-4 ${isLoading ? 'animate-spin' : ''}`} fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 1121.213 15M21 21v-5h-.581m0 0a8.003 8.003 0 01-15.357-2M21 16h-5"></path>
                </svg>
                <span>Refresh list</span>
              </button>
            </div>

            {/* Document Listing Table */}
            {isLoading && documents.length === 0 ? (
              <div className="py-20 text-center">
                <div className="inline-block animate-spin rounded-full h-8 w-8 border-4 border-slate-300 border-t-indigo-600 mb-4"></div>
                <p className="text-slate-500">Querying SQLite registry...</p>
              </div>
            ) : documents.length === 0 ? (
              <div className="py-20 text-center max-w-md mx-auto">
                <div className="text-slate-300 text-5xl mb-4 flex justify-center">
                  <svg className="w-16 h-16" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="1.5" d="M20 13V6a2 2 0 00-2-2H6a2 2 0 00-2 2v7m16 0v5a2 2 0 01-2 2H6a2 2 0 01-2-2v-5m16 0h-2.586a1 1 0 00-.707.293l-2.414 2.414a1 1 0 01-.707.293h-3.172a1 1 0 01-.707-.293l-2.414-2.414A1 1 0 006.586 13H4"></path>
                  </svg>
                </div>
                <h3 className="text-lg font-medium text-slate-800">No documents registered</h3>
                <p className="text-slate-500 text-sm mt-1 mb-6">Start by uploading PDF, DOCX, or TXT records using the Upload Desk.</p>
                <button
                  onClick={() => setActiveTab('upload')}
                  className="px-5 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl shadow-md text-sm font-medium transition duration-200"
                >
                  Upload documents
                </button>
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-left border-collapse">
                  <thead>
                    <tr className="bg-slate-50 text-slate-500 text-xs font-semibold uppercase border-b border-slate-200">
                      <th className="px-6 py-4">File Name</th>
                      <th className="px-6 py-4">Format</th>
                      <th className="px-6 py-4">Version</th>
                      <th className="px-6 py-4">Uploaded At</th>
                      <th className="px-6 py-4">Status</th>
                      <th className="px-6 py-4 text-right">Actions</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {documents.map((doc) => (
                      <tr key={doc.id} className="hover:bg-slate-50/80 transition duration-150">
                        <td className="px-6 py-4 font-medium text-slate-900 max-w-xs md:max-w-md truncate">
                          <span title={doc.file_name}>{doc.file_name}</span>
                        </td>
                        <td className="px-6 py-4">
                          <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-semibold ${
                            doc.file_name.endsWith('.pdf') 
                              ? 'bg-rose-50 text-rose-700' 
                              : doc.file_name.endsWith('.docx') 
                              ? 'bg-blue-50 text-blue-700' 
                              : 'bg-amber-50 text-amber-700'
                          }`}>
                            {doc.file_name.split('.').pop().toUpperCase()}
                          </span>
                        </td>
                        <td className="px-6 py-4">
                          <span className="text-slate-600 bg-slate-100 border border-slate-200 px-2 py-0.5 rounded text-xs font-semibold">
                            v{doc.version}
                          </span>
                        </td>
                        <td className="px-6 py-4 text-sm text-slate-500">
                          {formatDate(doc.uploaded_at)}
                        </td>
                        <td className="px-6 py-4">
                          <span className={`inline-flex items-center space-x-1.5 px-2.5 py-1 rounded-full text-xs font-medium ${
                            doc.status === 'Uploaded' 
                              ? 'bg-emerald-50 text-emerald-700' 
                              : 'bg-indigo-50 text-indigo-700'
                          }`}>
                            <span className={`w-1.5 h-1.5 rounded-full ${
                              doc.status === 'Uploaded' ? 'bg-emerald-500' : 'bg-indigo-500'
                            }`}></span>
                            <span>{doc.status}</span>
                          </span>
                        </td>
                        <td className="px-6 py-4 text-right">
                          <button
                            onClick={() => deleteDocument(doc.id)}
                            className="text-slate-400 hover:text-rose-600 p-1.5 rounded-lg hover:bg-rose-50 transition duration-200 inline-flex items-center"
                            title="Delete file"
                          >
                            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path>
                            </svg>
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        ) : (
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
            {/* Upload form container */}
            <div className="lg:col-span-2 space-y-6">
              <div 
                className={`bg-white border-2 border-dashed rounded-2xl p-8 text-center cursor-pointer transition duration-300 flex flex-col items-center justify-center min-h-[320px] ${
                  dragActive 
                    ? 'border-indigo-600 bg-indigo-50/40' 
                    : 'border-slate-300 hover:border-slate-400 bg-white'
                }`}
                onDragEnter={handleDrag}
                onDragOver={handleDrag}
                onDragLeave={handleDrag}
                onDrop={handleDrop}
                onClick={triggerFileInput}
              >
                <input
                  type="file"
                  ref={fileInputRef}
                  onChange={handleFileChange}
                  multiple
                  className="hidden"
                  accept=".pdf,.docx,.txt"
                />
                
                <div className="w-16 h-16 bg-indigo-50 text-indigo-600 rounded-2xl flex items-center justify-center mb-4 transition duration-300 transform group-hover:scale-105">
                  <svg className="w-8 h-8" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M7 16a4 4 0 01-.88-7.903A5 5 0 1115.9 6L16 6a5 5 0 011 9.9M15 13l-3-3m0 0l-3 3m3-3v12"></path>
                  </svg>
                </div>
                
                <h3 className="text-lg font-semibold text-slate-800">Drag & drop files here</h3>
                <p className="text-slate-400 text-sm mt-1 mb-4">or click to browse your local machine</p>
                <div className="inline-flex items-center space-x-1.5 text-xs text-slate-400 bg-slate-100 px-3 py-1.5 rounded-full font-medium">
                  <span>PDF, DOCX, TXT formats only</span>
                </div>
              </div>
            </div>

            {/* Upload Queue / Monitor panel */}
            <div className="lg:col-span-1">
              <div className="bg-white rounded-2xl shadow-sm border border-slate-200 p-6 h-full flex flex-col min-h-[350px]">
                <div className="flex items-center justify-between border-b border-slate-100 pb-4 mb-4">
                  <div>
                    <h3 className="font-semibold text-slate-900">Upload Console</h3>
                    <p className="text-slate-500 text-xs mt-0.5">Progress and status of active uploads.</p>
                  </div>
                  {uploadQueue.length > 0 && (
                    <button
                      onClick={clearQueue}
                      className="text-xs text-slate-500 hover:text-slate-700 bg-slate-100 hover:bg-slate-200/80 px-2 py-1.5 rounded-lg transition"
                    >
                      Clear
                    </button>
                  )}
                </div>

                {uploadQueue.length === 0 ? (
                  <div className="flex-1 flex flex-col items-center justify-center text-center py-8">
                    <div className="text-slate-300 mb-2">
                      <svg className="w-10 h-10" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2"></path>
                      </svg>
                    </div>
                    <p className="text-slate-400 text-sm">Console is idle. Drop some files to begin.</p>
                  </div>
                ) : (
                  <div className="flex-1 overflow-y-auto max-h-[350px] space-y-4 pr-1">
                    {uploadQueue.map((item, idx) => (
                      <div key={idx} className="p-3 bg-slate-50 rounded-xl border border-slate-200">
                        <div className="flex justify-between items-start mb-1.5">
                          <p className="text-xs font-semibold text-slate-900 truncate max-w-[70%]" title={item.name}>
                            {item.name}
                          </p>
                          <span className={`text-[10px] uppercase font-bold px-1.5 py-0.5 rounded ${
                            item.status === 'success' 
                              ? 'bg-emerald-100 text-emerald-800'
                              : item.status === 'skipped'
                              ? 'bg-amber-100 text-amber-800'
                              : item.status === 'error'
                              ? 'bg-rose-100 text-rose-800'
                              : 'bg-indigo-100 text-indigo-800'
                          }`}>
                            {item.status}
                          </span>
                        </div>
                        <p className="text-[10px] text-slate-400 mb-2">{item.size}</p>
                        
                        {item.status === 'uploading' && (
                          <div className="w-full bg-slate-200 rounded-full h-1.5 overflow-hidden">
                            <div 
                              className="bg-indigo-600 h-1.5 rounded-full transition-all duration-200" 
                              style={{ width: `${item.progress}%` }}
                            ></div>
                          </div>
                        )}

                        {item.message && (
                          <p className={`text-[10px] mt-1.5 leading-relaxed font-medium ${
                            item.status === 'error' ? 'text-rose-600' : 'text-slate-600'
                          }`}>
                            {item.message}
                          </p>
                        )}
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>
          </div>
        )}
      </main>
    </div>
  );
}
