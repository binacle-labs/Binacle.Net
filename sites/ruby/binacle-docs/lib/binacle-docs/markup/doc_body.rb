# frozen_string_literal: true

require 'binacle-sites-core'
require 'nokogiri'
require_relative 'bit_diagrams'
require_relative 'callouts'
require_relative 'code_blocks'
require_relative 'example_heads'
require_relative 'result_lists'
require_relative 'tables'
require_relative 'tabs'

module Binacle
  module Docs
    module Markup
      module DocBody
        def doc_body(input)
          Converter.new(input.to_s).to_html
        end

        # For a page that keeps its emoji and draws its own blocks.
        def doc_doors(input)
          Converter.new(input.to_s).doors_to_html
        end

        # Turns what kramdown and Rouge write into the design's markup. It runs on the rendered page, so the
        # heading ids are already made and the markdown stays as it is.
        class Converter
          include Binacle::SitesCore::Markup
          include Callouts
          include Tabs
          include CodeBlocks
          include ExampleHeads
          include ResultLists
          include BitDiagrams
          include Tables

          # A keycap or a picture, with whatever joins to it.
          OPENING_EMOJI = /
            \A\s*
            (?:[0-9#*]\u{FE0F}?\u{20E3}|\p{Extended_Pictographic})
            (?:\u{FE0F}|\u{200D}\p{Extended_Pictographic})*
            \s*
          /x
          EMOJI_PLACES = 'h2, h3, h4, h5, h6, p, li, li > a:first-child'

          BLOCK_CLASSES = {
            'p' => 'doc__text',
            'ul' => 'doc__list',
            'ol' => 'doc__list',
            'h2' => 'doc__heading doc__heading--2',
            'h3' => 'doc__heading doc__heading--3',
            'h4' => 'doc__heading doc__heading--4',
            'h5' => 'doc__heading doc__heading--4',
            'h6' => 'doc__heading doc__heading--4',
            'hr' => 'doc__rule',
            'blockquote' => 'doc__quote'
          }.freeze

          def initialize(html)
            @fragment = Nokogiri::HTML5.fragment(html)
          end

          def to_html
            drop_opening_emoji
            drop_rules_before_sections
            name_callouts(@fragment)
            name_code
            name_table_blocks
            name_lists
            name_blocks
            @fragment.to_html
          end

          def doors_to_html
            name_door_layout
            @fragment.to_html
          end

          private

          def drop_opening_emoji
            @fragment.css(EMOJI_PLACES).each do |element|
              text = element.children.first
              text.content = text.content.sub(OPENING_EMOJI, '') if text&.text?
            end
          end

          # A section draws its own line.
          def drop_rules_before_sections
            @fragment.css('hr').each do |rule|
              following = rule.next_element
              rule.remove if following.nil? || following.name == 'h2'
            end
          end

          # The heads and the calls are read off the finished code blocks, so the order matters.
          def name_code
            name_tabs(@fragment)
            name_folds(@fragment)
            name_docs_code_blocks(@fragment)
            name_example_heads(@fragment)
            name_http_lines(@fragment)
          end

          # The marked tables go first, or they would be drawn as plain ones.
          def name_table_blocks
            name_result_lists(@fragment)
            name_bit_diagrams(@fragment)
            name_docs_tables(@fragment)
          end

          def name_lists
            name_nested_lists
            name_door_layout
            name_labelled_lists(@fragment)
            name_steps
          end

          def name_nested_lists
            @fragment.css('li > ul, li > ol').each { |list| add_class(list, 'doc__list--nested') }
          end

          # The shared tiles, laid out as a grid when asked and full width otherwise.
          def name_door_layout
            name_doors(@fragment).each do |nav|
              nav['class'] = nav.classes.include?('doors--grid') ? 'doors doors--grid' : 'doors doors--full'
            end
          end

          def name_steps
            @fragment.css('ol.steps').each { |list| add_class(list, 'doc__steps') }
          end

          def name_blocks
            @fragment.element_children.each do |element|
              name = BLOCK_CLASSES[element.name]
              add_class(element, name) if name
            end
          end
        end
      end
    end
  end
end
