import React, { useEffect, useState } from 'react'
import api from '../api'

export default function Loglar() {
  const [logs, setLogs] = useState([])
  const [error, setError] = useState('')

  useEffect(() => {
    const fetchLogs = async () => {
      try {
        const res = await api.get('/api/log')
        setLogs(res.data)
      } catch (err) {
        setError('Loglar alınamadı: ' + (err.response?.data || err.message))
      }
    }
    fetchLogs()
  }, [])

  return (
    <div>
      <h2>Log Kayıtları</h2>
      {error && <p style={{color:'red'}}>{error}</p>}
      <table border="1" cellPadding="6" style={{marginTop: 12, borderCollapse: 'collapse'}}>
        <thead>
          <tr style={{background:'#f0f0f0'}}>
            <th>Tarih</th>
            <th>Kullanıcı</th>
            <th>IP</th>
            <th>İşlem</th>
            <th>Detay</th>
          </tr>
        </thead>
        <tbody>
          {logs.map((log, i) => (
            <tr key={i}>
              <td>{new Date(log.tarih).toLocaleString()}</td>
              <td>{log.kullaniciAdi || '-'}</td>
              <td>{log.ipAdres || '-'}</td>
              <td>{log.islem}</td>
              <td>{log.detay}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}