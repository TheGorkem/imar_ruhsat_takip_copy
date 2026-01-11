import React, { useState } from 'react'
import api from '../api'

export default function EvrakYukle() {
  const [file, setFile] = useState(null)
  const [basvuruId, setBasvuruId] = useState('')
  const [message, setMessage] = useState('')

  const upload = async (e) => {
    e.preventDefault()
    if (!file || !basvuruId) {
      setMessage('Lütfen dosya ve başvuru ID giriniz')
      return
    }

    const formData = new FormData()
    formData.append('file', file)
    formData.append('basvuruId', basvuruId)

    try {
      const res = await api.post('/api/evrak/upload', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      })
      setMessage('Başarılı: ' + res.data.message)
    } catch (err) {
      setMessage('Hata: ' + (err.response?.data || err.message))
    }
  }

  return (
    <div>
      <h2>Evrak Yükle</h2>
      <form onSubmit={upload}>
        <div style={{marginBottom: 8}}>
          <label>Başvuru ID: </label>
          <input value={basvuruId} onChange={e => setBasvuruId(e.target.value)} required />
        </div>
        <div style={{marginBottom: 8}}>
          <input type="file" onChange={e => setFile(e.target.files[0])} />
        </div>
        <button type="submit">Yükle</button>
      </form>
      {message && <p>{message}</p>}
    </div>
  )
}