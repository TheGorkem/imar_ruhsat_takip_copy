import React from 'react'
import ReactDOM from 'react-dom/client'
import { BrowserRouter, Routes, Route, Link } from 'react-router-dom'
import Basvurular from './pages/Basvurular'
import YeniBasvuru from './pages/YeniBasvuru'
import Login from './pages/Login'
import EvrakYukle from './pages/EvrakYukle'
import Loglar from './pages/Loglar'

ReactDOM.createRoot(document.getElementById('root')).render(
  <React.StrictMode>
    <BrowserRouter>
      <nav style={{padding: 12, borderBottom: '1px solid #ccc'}}>
        <Link to="/" style={{marginRight: 12}}>Başvurular</Link>
        <Link to="/yeni" style={{marginRight: 12}}>Yeni Başvuru</Link>
        <Link to="/login" style={{marginRight: 12}}>Giriş</Link>
        <Link to="/evrak" style={{marginRight: 12}}>Evrak Yükle</Link>
        <Link to="/loglar">Loglar</Link>
      </nav>
      <Routes>
        <Route path="/" element={<Basvurular />} />
        <Route path="/yeni" element={<YeniBasvuru />} />
        <Route path="/login" element={<Login />} />
        <Route path="/evrak" element={<EvrakYukle />} />
        <Route path="/loglar" element={<Loglar />} />
      </Routes>
    </BrowserRouter>
  </React.StrictMode>
)