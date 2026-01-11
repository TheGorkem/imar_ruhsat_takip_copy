import React, { useState } from "react";
import { Form, Input, Button, message, Card } from "antd";
import axios from "axios";

const YeniBasvuru = () => {
  const [loading, setLoading] = useState(false);

  const onFinish = async (values) => {
    setLoading(true);
    const token = localStorage.getItem("token");

    if (!token) {
      message.error("Lütfen önce giriş yapın!");
      setLoading(false);
      return;
    }

    try {
      await axios.post("http://localhost:5000/api/basvuru", values, {
        headers: {
          Authorization: `Bearer ${token}`,
          "Content-Type": "application/json",
        },
      });

      message.success("Başvuru başarıyla oluşturuldu!");
      document.getElementById("basvuruForm").resetFields();
    } catch (error) {
      console.error("Başvuru hatası:", error);
      message.error(
        error.response?.data?.message ||
          "Başvuru oluşturulurken bir hata oluştu!"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div
      style={{
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        minHeight: "100vh",
        backgroundColor: "#f5f5f5",
        padding: 20,
      }}
    >
      <Card
        title="Yeni Ruhsat Başvurusu"
        style={{ width: 600, borderRadius: 10, boxShadow: "0 2px 8px rgba(0,0,0,0.15)" }}
      >
        <Form
          id="basvuruForm"
          layout="vertical"
          onFinish={onFinish}
          autoComplete="off"
        >
          <Form.Item
            label="Ad"
            name="adi"
            rules={[{ required: true, message: "Ad girilmesi zorunludur!" }]}
          >
            <Input placeholder="Adınızı girin" />
          </Form.Item>

          <Form.Item
            label="Soyad"
            name="soyadi"
            rules={[{ required: true, message: "Soyad girilmesi zorunludur!" }]}
          >
            <Input placeholder="Soyadınızı girin" />
          </Form.Item>

          <Form.Item
            label="Dosya No"
            name="dosyaNo"
            rules={[{ required: true, message: "Dosya numarası zorunludur!" }]}
          >
            <Input placeholder="Dosya numarasını girin" />
          </Form.Item>

          <Form.Item
            label="Mahalle"
            name="mahalle"
            rules={[{ required: true, message: "Mahalle adı zorunludur!" }]}
          >
            <Input placeholder="Mahalle adı girin" />
          </Form.Item>

          <Form.Item label="Açıklama" name="aciklama">
            <Input.TextArea placeholder="Ek açıklama (isteğe bağlı)" rows={3} />
          </Form.Item>

          <Form.Item>
            <Button
              type="primary"
              htmlType="submit"
              loading={loading}
              block
            >
              Başvuru Oluştur
            </Button>
          </Form.Item>
        </Form>
      </Card>
    </div>
  );
};

export default YeniBasvuru;