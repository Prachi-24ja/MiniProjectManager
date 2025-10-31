import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import api from '../api';

export default function ProjectDetails() {
  const { id } = useParams();
  const [project, setProject] = useState<any>(null);
  const [taskTitle, setTaskTitle] = useState('');

  const load = async () => {
    const res = await api.get(`/projects/${id}`);
    setProject(res.data);
  };

  useEffect(()=>{ if(id) load(); }, [id]);

  const addTask = async () => {
    if(!taskTitle) return;
    await api.post(`/projects/${id}/tasks`, { title: taskTitle });
    setTaskTitle('');
    load();
  };

  const toggle = async (taskId:number) => {
    await api.put(`/projects/${id}/tasks/${taskId}/toggle`);
    load();
  };

  const del = async (taskId:number) => {
    if(!confirm('Delete task?')) return;
    await api.delete(`/projects/${id}/tasks/${taskId}`);
    load();
  };

  if(!project) return <div>Loading...</div>;

  return (
    <div style={{maxWidth:800, margin:'2rem auto'}}>
      <h2>{project.title}</h2>
      <p>{project.description}</p>
      <div>
        <input placeholder="New task" value={taskTitle} onChange={e=>setTaskTitle(e.target.value)} />
        <button onClick={addTask}>Add Task</button>
      </div>
      <ul>
        {project.tasks.map((t:any)=>(
          <li key={t.id}>
            <span onClick={()=>toggle(t.id)} style={{textDecoration: t.isCompleted ? 'line-through' : 'none', cursor:'pointer'}}>{t.title}</span>
            <button onClick={()=>del(t.id)}>Delete</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
