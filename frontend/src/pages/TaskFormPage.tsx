import { useEffect } from 'react'
import { useForm, Controller } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useNavigate, useParams } from 'react-router-dom'
import { useCreateTaskMutation, useUpdateTaskMutation, useGetTaskQuery } from '../store/api'
import { Priority } from '../types'
import TagSelect from '../components/TagSelect'
import { PHONE_REGEX } from '../utils/validators'

const schema = z.object({
  title: z.string().min(1, 'Title is required').max(200, 'Max 200 characters'),
  description: z.string().max(2000, 'Max 2000 characters').optional(),
  dueDate: z.string().min(1, 'Due date is required'),
  priority: z.nativeEnum(Priority, { errorMap: () => ({ message: 'Select a priority' }) }),
  fullName: z.string().min(2, 'Full name is required').max(150, 'Max 150 characters'),
  telephone: z
    .string()
    .min(1, 'Telephone is required')
    .regex(PHONE_REGEX, 'Invalid telephone number (digits only, 9-15 numbers)'),
  email: z.string().min(1, 'Email is required').email('Invalid email address'),
  tagIds: z.array(z.number()).default([]),
})

type FormData = z.infer<typeof schema>

export default function TaskFormPage() {
  const { id } = useParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const { data: existing, isLoading: loadingTask } = useGetTaskQuery(Number(id), {
    skip: !isEdit,
  })
  const [createTask, { isLoading: creating }] = useCreateTaskMutation()
  const [updateTask, { isLoading: updating }] = useUpdateTaskMutation()

  const {
    register,
    handleSubmit,
    control,
    reset,
    setValue,
    formState: { errors },
  } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: { tagIds: [], priority: Priority.Medium },
  })

  useEffect(() => {
    if (existing) {
      reset({
        title: existing.title,
        description: existing.description ?? '',
        dueDate: existing.dueDate.slice(0, 16),
        priority: existing.priority,
        fullName: existing.fullName,
        telephone: existing.telephone,
        email: existing.email,
        tagIds: existing.tags.map((t) => t.id),
      })
    }
  }, [existing, reset])

  const onSubmit = async (data: FormData) => {
    const payload = {
      ...data,
      dueDate: new Date(data.dueDate).toISOString(),
      tagIds: data.tagIds ?? [],
    }
    if (isEdit) {
      await updateTask({ id: Number(id), body: payload }).unwrap()
    } else {
      await createTask(payload).unwrap()
    }
    navigate('/')
  }

  if (isEdit && loadingTask) return <p className="state-msg">Loading task…</p>

  const isBusy = creating || updating

  return (
    <div className="form-page">
      <h2>{isEdit ? 'Edit Task' : 'New Task'}</h2>

      <form onSubmit={handleSubmit(onSubmit)} noValidate className="task-form">
        {/* Title */}
        <div className="form-group">
          <label htmlFor="title">Title *</label>
          <input id="title" {...register('title')} className={errors.title ? 'error' : ''} />
          {errors.title && <span className="field-error">{errors.title.message}</span>}
        </div>

        {/* Description */}
        <div className="form-group">
          <label htmlFor="description">Description</label>
          <textarea id="description" rows={3} {...register('description')} />
          {errors.description && <span className="field-error">{errors.description.message}</span>}
        </div>

        {/* Due Date + Priority */}
        <div className="form-row">
          <div className="form-group">
            <div className="label-row">
              <label htmlFor="dueDate">Due Date & Time *</label>
              <button
                type="button"
                className="btn-now"
                onClick={() => {
                  const now = new Date()
                  now.setSeconds(0, 0)
                  setValue('dueDate', now.toISOString().slice(0, 16), { shouldValidate: true })
                }}
              >
                Now
              </button>
            </div>
            <input
              id="dueDate"
              type="datetime-local"
              {...register('dueDate')}
              className={errors.dueDate ? 'error' : ''}
            />
            {errors.dueDate && <span className="field-error">{errors.dueDate.message}</span>}
          </div>

          <div className="form-group">
            <label htmlFor="priority">Priority *</label>
            <select id="priority" {...register('priority')} className={errors.priority ? 'error' : ''}>
              {Object.values(Priority).map((p) => (
                <option key={p} value={p}>{p}</option>
              ))}
            </select>
            {errors.priority && <span className="field-error">{errors.priority.message}</span>}
          </div>
        </div>

        {/* User Details */}
        <fieldset className="fieldset">
          <legend>User Details</legend>

          <div className="form-group">
            <label htmlFor="fullName">Full Name *</label>
            <input id="fullName" {...register('fullName')} className={errors.fullName ? 'error' : ''} />
            {errors.fullName && <span className="field-error">{errors.fullName.message}</span>}
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="telephone">Telephone *</label>
              <input id="telephone" type="tel" {...register('telephone')} className={errors.telephone ? 'error' : ''} />
              {errors.telephone && <span className="field-error">{errors.telephone.message}</span>}
            </div>

            <div className="form-group">
              <label htmlFor="email">Email *</label>
              <input id="email" type="email" {...register('email')} className={errors.email ? 'error' : ''} />
              {errors.email && <span className="field-error">{errors.email.message}</span>}
            </div>
          </div>
        </fieldset>

        {/* Tags */}
        <div className="form-group">
          <label>Tags</label>
          <Controller
            name="tagIds"
            control={control}
            render={({ field }) => (
              <TagSelect value={field.value} onChange={field.onChange} />
            )}
          />
        </div>

        {/* Actions */}
        <div className="form-actions">
          <button type="button" className="btn btn-secondary" onClick={() => navigate('/')}>
            Cancel
          </button>
          <button type="submit" className="btn btn-primary" disabled={isBusy}>
            {isBusy ? 'Saving…' : isEdit ? 'Update Task' : 'Create Task'}
          </button>
        </div>
      </form>
    </div>
  )
}
