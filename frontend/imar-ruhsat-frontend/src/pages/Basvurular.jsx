import React, { useEffect, useState } from 'react'
import api from '../api'

export default function Basvurular() {
    const [list, setList] = useState([])
    const [loading, setLoading] = useState(true)

    useEffect(() => {
        api.get('/api/basvuru')
            .then(res => setList(res.data))
            .catch(err => console.error(err))
            .finally(() => setLoading(false))
    }, [])

    if (loading) return <div>Yükleniyor...</div>

    return (
        <div>
            <h2>Başvurular</h2>
            <table border="1" cellPadding="6" style={{borderCollapse: 'collapse', width: '100%'}}>
                <thead>
                <tr>
                    <th>ID</th>
                    <th>Vatandaş</th>
                    <th>Parsel No</th>
                    <th>Durum</th>
                    <th>Başvuru Tarihi</th>
                </tr>
                </thead>
                <tbody>
                {list.map(b => (
                    <tr key={b.basvuruId}>
                        <td>{b.basvuruId}</td>
                        <td>{b.vatandas ? `${b.vatandas.ad} ${b.vatandas.soyad}` : '-'}</td>
                        <td>{b.parselNo}</td>
                        <td>{b.durum}</td>
                        <td>{new Date(b.basvuruTarihi).toLocaleString()}</td>
                    </tr>
                ))}
                </tbody>
            </table>
        </div>
    )
}