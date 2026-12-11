# frozen_string_literal: true

require 'spec_helper'

RSpec.describe Binacle::Docs::Pager, :aggregate_failures do
  let(:pages) do
    {
      kubernetes: entry('Kubernetes', '/k8s/', { 'order' => 3 }),
      k8s_minimal: entry('Minimal', '/k8s/minimal/', { 'parent' => 'Kubernetes', 'order' => 1 }),
      docker: entry('Docker', '/docker/', { 'order' => 2 }),
      hidden: entry('Hidden', '/hidden/', { 'exclude' => true }),
      docker_minimal: entry('Minimal', '/docker/minimal/', { 'parent' => 'Docker', 'order' => 1 }),
      start: entry('Quick Start Guide', '/start/', { 'order' => 1 }, { 'menu_title' => 'Start' }),
      index: entry('Welcome', '/', { 'exclude' => true })
    }
  end

  before { described_class.new(pages.values, pages[:index]).stamp }

  def page(data, url)
    instance_double(Jekyll::Document, data: data, url: url)
  end

  def entry(title, url, nav = {}, extra = {})
    page({ 'title' => title, 'nav' => nav }.merge(extra), url)
  end

  def pager(name)
    pages[name].data['prev_next']
  end

  it 'starts at the index, with no previous' do
    expect(pager(:index)).to eq('next' => { 'title' => 'Start', 'url' => '/start/' })
  end

  it 'walks the menu in order, children after their parent' do
    expect(pager(:docker)['next']['url']).to eq('/docker/minimal/')
    expect(pager(:docker_minimal)['next']['url']).to eq('/k8s/')
  end

  it 'calls the index Home' do
    expect(pager(:start)['previous']).to eq('title' => 'Home', 'url' => '/')
  end

  it 'uses the menu title' do
    expect(pager(:docker)['previous']['title']).to eq('Start')
  end

  it 'names the parent where two pages share a title' do
    expect(pager(:kubernetes)['previous']['title']).to eq('Docker / Minimal')
    expect(pager(:kubernetes)['next']['title']).to eq('Kubernetes / Minimal')
  end

  it 'ends at the last page, with no next' do
    expect(pager(:k8s_minimal).keys).to eq(['previous'])
  end

  it 'gives a page out of the menu no pager' do
    expect(pager(:hidden)).to be_nil
  end

  it 'walks past a page with no title' do
    nameless = page({ 'nav' => { 'order' => 1 } }, '/nameless/')
    other = entry('Other', '/other/', { 'order' => 2 })
    described_class.new([nameless, other], nil).stamp

    expect(nameless.data['prev_next']['next']['url']).to eq('/other/')
  end

  it 'works with no index' do
    lone = entry('Lone', '/lone/')
    described_class.new([lone], nil).stamp

    expect(lone.data['prev_next']).to eq({})
  end
end
